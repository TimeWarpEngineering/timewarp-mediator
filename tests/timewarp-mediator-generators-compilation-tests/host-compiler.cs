#region Purpose
// Compiles an in-memory host assembly with MediatorGenerator, the way a generator-referencing project builds.
#endregion

#region Design
// A host runs the generator and the analyzer. TimeWarpMediatorGenerator=true makes the analyzer
// leave TWM001–TWM003 to the generator. Diagnostics here are both.
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

internal static class HostCompiler
{
  internal const string DefaultNamespace = "TimeWarp.Mediator.Generated";

  internal static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

  // The SDK suppresses CS1701/CS1702 (assembly unification) by default; match it.
  internal static readonly CSharpCompilationOptions CompilationOptions = new CSharpCompilationOptions(
          OutputKind.DynamicallyLinkedLibrary,
          nullableContextOptions: NullableContextOptions.Enable)
      .WithSpecificDiagnosticOptions(new Dictionary<string, ReportDiagnostic>
      {
        ["CS1701"] = ReportDiagnostic.Suppress,
        ["CS1702"] = ReportDiagnostic.Suppress,
      });

  internal static HostCompilation Compile(
      string assemblyName,
      string source,
      params MetadataReference[] hostReferences)
  {
    return CompileWithReferences(assemblyName, source, GetBaseReferences().Concat(hostReferences));
  }

  internal static HostCompilation Compile(
      string assemblyName,
      string source,
      IIncrementalGenerator additionalGenerator,
      params MetadataReference[] hostReferences)
  {
    return CompileWithReferences(
        assemblyName,
        source,
        GetBaseReferences().Concat(hostReferences),
        additionalGenerator: additionalGenerator);
  }

  internal static HostCompilation CompileSigned(
      string assemblyName,
      string source,
      ImmutableArray<byte> publicKey,
      params MetadataReference[] hostReferences)
  {
    CSharpCompilationOptions options = CompilationOptions.WithCryptoPublicKey(publicKey);
    return CompileWithReferences(
        assemblyName,
        source,
        GetBaseReferences().Concat(hostReferences),
        compilationOptions: options);
  }

  // Exact reference set, for hosts that are missing TimeWarp.Mediator or the MS.DI abstractions.
  internal static HostCompilation CompileWithReferences(
      string assemblyName,
      string source,
      IEnumerable<MetadataReference> references,
      string generatedNamespace = DefaultNamespace,
      CSharpCompilationOptions? compilationOptions = null,
      IIncrementalGenerator? additionalGenerator = null)
  {
    CSharpCompilation compilation = CSharpCompilation.Create(
        assemblyName,
        syntaxTrees: new[] { CSharpSyntaxTree.ParseText(source, ParseOptions) },
        references: references,
        options: compilationOptions ?? CompilationOptions);

    GeneratorDriver driver = CreateDriver(
        generatedNamespace: generatedNamespace,
        additionalGenerator: additionalGenerator);

    driver.RunGeneratorsAndUpdateCompilation(
        compilation,
        out Microsoft.CodeAnalysis.Compilation output,
        out ImmutableArray<Diagnostic> generatorDiagnostics);

    ImmutableArray<Diagnostic> analyzerDiagnostics = output
        .WithAnalyzers(
            ImmutableArray.Create<DiagnosticAnalyzer>(new TimeWarp.Mediator.Analyzers.RequestHandlerAnalyzer()),
            new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, CreateOptionsProvider(generatedNamespace)))
        .GetAnalyzerDiagnosticsAsync()
        .GetAwaiter()
        .GetResult();

    return new HostCompilation(
        output,
        generatorDiagnostics.AddRange(analyzerDiagnostics).AddRange(output.GetDiagnostics()));
  }

  internal static GeneratorDriver CreateDriver(
      bool trackSteps = false,
      string generatedNamespace = DefaultNamespace,
      IIncrementalGenerator? additionalGenerator = null)
  {
    ISourceGenerator[] generators = additionalGenerator is null
        ? new ISourceGenerator[] { new MediatorGenerator().AsSourceGenerator() }
        : new ISourceGenerator[] { new MediatorGenerator().AsSourceGenerator(), additionalGenerator.AsSourceGenerator() };
    return CSharpGeneratorDriver.Create(
        generators: generators,
        additionalTexts: null,
        parseOptions: ParseOptions,
        optionsProvider: CreateOptionsProvider(generatedNamespace),
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: trackSteps));
  }

  internal static AnalyzerConfigOptionsProvider CreateOptionsProvider(string generatedNamespace, string generator = "true")
  {
    return new BuildPropertyOptionsProvider(new Dictionary<string, string>
    {
      ["build_property.TimeWarpMediatorAssembly"] = "true",
      ["build_property.TimeWarpMediatorGenerator"] = generator,
      ["build_property.TimeWarpMediatorNamespace"] = generatedNamespace,
    });
  }

  // A member assembly compiled without the generator, as a referenced library project would be.
  internal static MetadataReference CompileLibrary(string assemblyName, string source)
  {
    return MetadataReference.CreateFromImage(CompileLibraryImage(assemblyName, source));
  }

  // The emitted image, for runtime tests that load the library beside the host.
  // metadataOnly matches the reference assembly a ProjectReference hands to csc.
  internal static byte[] CompileLibraryImage(string assemblyName, string source, bool metadataOnly = false)
  {
    CSharpCompilation compilation = CSharpCompilation.Create(
        assemblyName,
        syntaxTrees: new[] { CSharpSyntaxTree.ParseText(source, ParseOptions) },
        references: GetBaseReferences(),
        options: CompilationOptions);
    using MemoryStream stream = new();
    EmitResult result = compilation.Emit(
        stream,
        options: metadataOnly ? new EmitOptions(metadataOnly: true) : null);
    result.Success.ShouldBeTrue(string.Join(Environment.NewLine, result.Diagnostics));
    return stream.ToArray();
  }

  internal static IEnumerable<MetadataReference> GetBaseReferences()
  {
    List<MetadataReference> references = GetSystemReferences();
    references.Add(MetadataReference.CreateFromFile(typeof(IMediator).Assembly.Location));
    references.Add(MetadataReference.CreateFromFile(typeof(Microsoft.Extensions.DependencyInjection.IServiceCollection).Assembly.Location));
    return references;
  }

  internal static List<MetadataReference> GetSystemReferences()
  {
    List<MetadataReference> references = new();
    string? trusted = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
    if (trusted is not null)
    {
      foreach (string path in trusted.Split(Path.PathSeparator))
      {
        string fileName = Path.GetFileName(path);
        if (fileName.StartsWith("System.", StringComparison.Ordinal)
            || fileName is "mscorlib.dll" or "netstandard.dll")
        {
          references.Add(MetadataReference.CreateFromFile(path));
        }
      }
    }

    return references;
  }

  private sealed class BuildPropertyOptionsProvider : AnalyzerConfigOptionsProvider
  {
    private static readonly AnalyzerConfigOptions Empty = new DictionaryOptions(new Dictionary<string, string>());

    public BuildPropertyOptionsProvider(IReadOnlyDictionary<string, string> globalOptions)
    {
      GlobalOptions = new DictionaryOptions(globalOptions);
    }

    public override AnalyzerConfigOptions GlobalOptions { get; }

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => Empty;

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => Empty;
  }

  private sealed class DictionaryOptions : AnalyzerConfigOptions
  {
    private readonly IReadOnlyDictionary<string, string> Values;

    public DictionaryOptions(IReadOnlyDictionary<string, string> values)
    {
      Values = values;
    }

    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
    {
      return Values.TryGetValue(key, out value);
    }
  }
}

internal sealed class HostCompilation
{
  public HostCompilation(Microsoft.CodeAnalysis.Compilation compilation, ImmutableArray<Diagnostic> diagnostics)
  {
    Compilation = compilation;
    Diagnostics = diagnostics;
  }

  public Microsoft.CodeAnalysis.Compilation Compilation { get; }

  public ImmutableArray<Diagnostic> Diagnostics { get; }

  public MetadataReference ToMetadataReference()
  {
    using MemoryStream stream = new();
    EmitResult result = Compilation.Emit(stream);
    result.Success.ShouldBeTrue(string.Join(Environment.NewLine, result.Diagnostics));
    return MetadataReference.CreateFromImage(stream.ToArray());
  }

  internal Diagnostic[] Problems() =>
      Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ToArray();

  internal Diagnostic[] Errors() =>
      Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();

  internal string MediatorSource()
  {
    return string.Join(
        "\n",
        Compilation.SyntaxTrees
            .Where(tree => tree.FilePath.Contains("Mediator.g.cs", StringComparison.Ordinal))
            .Select(tree => tree.GetText().ToString()));
  }

  internal static string Span(Diagnostic diagnostic)
  {
    diagnostic.Location.SourceTree.ShouldNotBeNull();
    return diagnostic.Location.SourceTree!.GetText().ToString(diagnostic.Location.SourceSpan);
  }

  // Load runtime images beside the host so it resolves its referenced member libraries.
  internal Assembly Load(params byte[][] companions)
  {
    using MemoryStream stream = new();
    EmitResult result = Compilation.Emit(stream);
    result.Success.ShouldBeTrue(string.Join(Environment.NewLine, result.Diagnostics));
    stream.Position = 0;
    AssemblyLoadContext context = new(Compilation.AssemblyName, isCollectible: true);
    List<Assembly> loaded = new();
    foreach (byte[] companion in companions)
    {
      using MemoryStream image = new(companion);
      loaded.Add(context.LoadFromStream(image));
    }

    context.Resolving += (_, name) =>
        loaded.FirstOrDefault(companion => companion.GetName().Name == name.Name);
    return context.LoadFromStream(stream);
  }

  internal static ServiceProvider Provider(Assembly assembly, Action<ServiceCollection>? configure = null)
  {
    ServiceCollection services = new();
    AddGenerated(assembly, services);
    configure?.Invoke(services);
    return services.BuildServiceProvider();
  }

  internal static void AddGenerated(Assembly assembly, IServiceCollection services)
  {
    MethodInfo add = assembly
        .GetType(HostCompiler.DefaultNamespace + ".TimeWarpMediatorGeneratedServiceCollectionExtensions", true)!
        .GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Single(method => method.Name == "AddGeneratedMediator" && !method.IsGenericMethod);
    add.Invoke(null, [services]);
  }

  internal static ISender Sender(IServiceScope scope, Assembly assembly)
  {
    Type mediator = assembly.GetType(HostCompiler.DefaultNamespace + ".Mediator", true)!;
    return (ISender)scope.ServiceProvider.GetRequiredService(mediator);
  }

  // Keep scopes alive for tests that use the mediator after this method returns.
  private static readonly System.Collections.Concurrent.ConcurrentBag<object> Roots = new();

  internal static IMediator CreateMediator(Assembly assembly)
  {
    ServiceProvider provider = Provider(assembly);
    IServiceScope scope = provider.CreateScope();
    Roots.Add(provider);
    Roots.Add(scope);
    return (IMediator)Sender(scope, assembly);
  }

  public ManifestDocument Manifest(string generatedNamespace = HostCompiler.DefaultNamespace)
  {
    IFieldSymbol json = GetType(generatedNamespace + ".MediatorManifest")
        .GetMembers("Json")
        .OfType<IFieldSymbol>()
        .Single();
    return ManifestDocument.Parse((string) json.ConstantValue!);
  }

  public INamedTypeSymbol GetType(string metadataName)
  {
    INamedTypeSymbol? type = Compilation.Assembly.GetTypeByMetadataName(metadataName);
    type.ShouldNotBeNull(metadataName + " was not generated");
    return type;
  }
}