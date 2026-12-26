#region Purpose
// Incremental generator: equatable host and reference facts, then Mediator, scoped Sender/Publisher, and manifest.
#endregion

#region Design
// TimeWarp.Mediator and TimeWarp.Mediator.Generators must have the same version.
// Only an explicit false disables generation. Direct Roslyn hosts may omit the package props.
// Generated code names TimeWarp.Mediator.IMediator and the MS.DI abstractions. When one cannot
// be resolved (for example a project that references only the Generators package) the generator
// emits nothing and reports TWM008 once, instead of a wall of CS0234/CS0246 inside .g.cs files.
// Pipeline: Options, host syntax candidates, and referenced assemblies (MetadataReferencesProvider
// plus the compilation assembly name and public key) are equatable records. The name and key are
// a Select over CompilationProvider, so an unrelated edit compares equal and the steps downstream
// stay Cached. ForAttributeWithMetadataName is not used: that API combines CompilationProvider,
// which re-runs the transform on every edit (Unchanged, not Cached). Syntax providers with a narrow
// predicate are the host candidate source. The diagnostics output re-joins the Compilation only to
// put each span back on its syntax tree.
// The generator owns handler binding and pipeline mismatch errors in its host. The analyzer sees
// TimeWarpMediatorGenerator=true and skips them, so each is reported once. It also reports
// TWM012 when a GeneratedHandlerAttribute name is not constant or not a type name. A missing
// handler may come from another generator, so the analyzer checks after they all run.
// GeneratedRequestPatternAttribute has its own syntax provider over attributed type declarations.
// Its expansions become Send arms here; a pattern that cannot be read or expanded is TWM013 here,
// and a missing or mismatched request or handler is the analyzer's TWM013.
#endregion

namespace TimeWarp.Mediator.Generators;

[Generator]
public sealed class MediatorGenerator : IIncrementalGenerator
{
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    IncrementalValueProvider<MembershipOptions?> options = context.AnalyzerConfigOptionsProvider
        .Select(static (provider, _) =>
        {
          AnalyzerConfigOptions properties = provider.GlobalOptions;
          return properties.TryGetValue(Membership.GeneratorPropertyName, out string? value)
              && string.Equals(value?.Trim(), "false", StringComparison.OrdinalIgnoreCase)
              ? null
              : MembershipOptions.Read(properties);
        })
        .WithTrackingName(TrackingNames.Options);

    IncrementalValueProvider<HostIdentity> identity = context.CompilationProvider
        .Select(static (compilation, _) => HostIdentity.From(compilation));

    IncrementalValuesProvider<TypeFact> typeFacts = context.SyntaxProvider
        .CreateSyntaxProvider(CandidateExtractor.IsTypeCandidate, CandidateExtractor.ExtractType)
        .Where(static fact => fact is not null)
        .Select(static (fact, _) => fact!);

    IncrementalValuesProvider<BehaviorFact> behaviorFacts = context.SyntaxProvider
        .CreateSyntaxProvider(CandidateExtractor.IsBehaviorAttribute, CandidateExtractor.ExtractBehavior)
        .Where(static behavior => behavior is not null)
        .Select(static (behavior, _) => behavior!);

    IncrementalValuesProvider<string> declaredRuntime = context.SyntaxProvider
        .CreateSyntaxProvider(CandidateExtractor.IsRuntimeDeclaration, CandidateExtractor.ExtractRuntimeName)
        .Where(static name => name is not null)
        .Select(static (name, _) => name!);

    IncrementalValuesProvider<RequestPatternFact> patternFacts = context.SyntaxProvider
        .CreateSyntaxProvider(CandidateExtractor.IsPatternCandidate, CandidateExtractor.ExtractPatterns)
        .Where(static fact => fact is not null)
        .Select(static (fact, _) => fact!);

    IncrementalValueProvider<HostInput> host = typeFacts
        .Collect()
        .Combine(behaviorFacts.Collect())
        .Combine(declaredRuntime.Collect())
        .Combine(patternFacts.Collect())
        .Select(static (pair, _) => new HostInput(
            new EquatableArray<TypeFact>(pair.Left.Left.Left),
            new EquatableArray<BehaviorFact>(pair.Left.Left.Right),
            new EquatableArray<string>(pair.Left.Right),
            new EquatableArray<RequestPatternFact>(pair.Right)))
        .WithTrackingName(TrackingNames.HostCandidates);

    IncrementalValueProvider<ReferencedInput> referenced = context.MetadataReferencesProvider
        .Collect()
        .Combine(identity)
        .Select(static (pair, cancellationToken) => ReferencedAssemblyCandidates.Read(pair.Left, pair.Right, cancellationToken))
        .WithTrackingName(TrackingNames.ReferencedAssemblies);

    IncrementalValueProvider<MediatorModel> model = host
        .Combine(referenced)
        .Combine(options)
        .Select(static (pair, cancellationToken) => pair.Right is null
            ? new MediatorModel(EquatableArray<GeneratedSource>.Empty, EquatableArray<DiagnosticInfo>.Empty)
            : CandidateGraph.Create(pair.Left.Left, pair.Left.Right, pair.Right, cancellationToken))
        .WithTrackingName(TrackingNames.Model);

    IncrementalValueProvider<EquatableArray<GeneratedSource>> sources = model
        .Select(static (value, _) => value.Sources)
        .WithTrackingName(TrackingNames.Sources);

    IncrementalValueProvider<EquatableArray<DiagnosticInfo>> diagnostics = model
        .Select(static (value, _) => value.Diagnostics)
        .WithTrackingName(TrackingNames.Diagnostics);

    context.RegisterSourceOutput(sources, static (productionContext, generated) =>
    {
      foreach (GeneratedSource source in generated)
      {
        productionContext.AddSource(source.HintName, SourceText.From(source.Text, Encoding.UTF8));
      }
    });

    context.RegisterSourceOutput(diagnostics.Combine(context.CompilationProvider), static (productionContext, input) =>
    {
      foreach (DiagnosticInfo diagnostic in input.Left)
      {
        productionContext.ReportDiagnostic(diagnostic.ToDiagnostic(input.Right));
      }
    });
  }

}