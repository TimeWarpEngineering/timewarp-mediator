#region Purpose
// Table-driven host shapes: each compiles under the generator with no warnings or errors and binds
// the handlers the manifest lists (013-012, G-23). Compare analyzer and generator membership,
// message scopes and diagnostics on the same compilation.
#endregion

#region Design
// One row per source shape; the row names the request/notification bindings it must produce, so a
// shape that compiles but silently drops a handler still fails. The manifest preserves @ escapes.
// We keep both graphs because the analyzer needs symbols and the generator uses incremental facts.
// Each change to a shared rule in either graph needs a fixture here.
// In a generator host the analyzer defers TWM001–003 to the generator. Run its symbol walk
// directly on the same input so neither side sees the other's output.
#endregion

extern alias analyzer;

using Analyzer = analyzer::TimeWarp.Mediator.Analyzers;

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed partial class ShapeMatrixTests
{
  [Theory]
  [MemberData(nameof(Shapes))]
  public void AnalyzerAndGeneratorAgreeOnBindings(string shape)
  {
    CompareGraphs(ShapeSources[shape].Source, []);
  }

  [Fact]
  public void AnalyzerAndGeneratorAgreeOnMissingDuplicateAndMismatchedHandlers()
  {
    const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;

        namespace Shapes;
        public sealed class Missing : IRequest<int> { }
        public sealed class Duplicate : IRequest<int> { }
        public sealed class Second : IRequestHandler<Duplicate, int>
        {
          public ValueTask<int> Handle(Duplicate request, CancellationToken cancellationToken) => default;
        }
        public sealed class First : IRequestHandler<Duplicate, int>
        {
          public ValueTask<int> Handle(Duplicate request, CancellationToken cancellationToken) => default;
        }

        public sealed class Client { }
        public sealed class Server { }
        [MediatorScope(typeof(Client))]
        public sealed class Changed : INotification { }
        [MediatorScope(typeof(Server))]
        public sealed class Listener : INotificationHandler<Changed>
        {
          public ValueTask Handle(Changed notification, CancellationToken cancellationToken) => default;
        }
        """;

    CompareGraphs(source, ["TWM001", "TWM002", "TWM003"]);
  }

  [Fact]
  public void AnalyzerAndGeneratorIncludeOnlyMarkedReferences()
  {
    MetadataReference member = HostCompiler.CompileLibrary("Member", """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        [assembly: MediatorAssembly]
        namespace Member;
        public sealed class Ping : IRequest<int> { }
        public sealed class PingHandler : IRequestHandler<Ping, int>
        {
          public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => default;
        }
        public sealed class Client { }
        [MediatorScope(typeof(Client))]
        public sealed class Changed : INotification { }
        [MediatorScope(typeof(Client))]
        public sealed class Listener : INotificationHandler<Changed>
        {
          public ValueTask Handle(Changed notification, CancellationToken cancellationToken) => default;
        }
        """);
    MetadataReference excluded = HostCompiler.CompileLibrary("Unmarked", """
        using TimeWarp.Mediator;
        namespace Unmarked;
        public sealed class Missing : IRequest<int> { }
        """);

    ManifestDocument manifest = CompareGraphs(ShapeSources["Empty"].Source, [], member, excluded);

    manifest.Membership.Order(StringComparer.Ordinal).ShouldBe(new[] { "GraphComparison", "Member" });
    manifest.Request("Member.Ping").Handler.ShouldBe("Member.PingHandler");
    manifest.Notification("Member.Changed").Scope.ShouldBe("Member.Client");
  }

  [Fact]
  public void AnalyzerAndGeneratorCountADifferentResponseOnADerivedHandlerAsADuplicate()
  {
    const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        namespace Shapes;
        public sealed class Ping : IRequest<int>, IRequest<string> { }
        public class BaseHandler : IRequestHandler<Ping, int>
        {
          public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => default;
        }
        public sealed class DerivedHandler : BaseHandler, IRequestHandler<Ping, string>
        {
          ValueTask<string> IRequestHandler<Ping, string>.Handle(Ping request, CancellationToken cancellationToken) => default;
        }
        """;

    CompareGraphs(source, ["TWM002"]);
  }

  private static ManifestDocument CompareGraphs(
      string source,
      string[] expectedDiagnostics,
      params MetadataReference[] references)
  {
    CSharpCompilation input = CSharpCompilation.Create(
        "GraphComparison",
        new[] { CSharpSyntaxTree.ParseText(source, HostCompiler.ParseOptions) },
        HostCompiler.GetBaseReferences().Concat(references),
        HostCompiler.CompilationOptions);
    input.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ShouldBeEmpty();

    Analyzer.MembershipOptions options = Analyzer.MembershipOptions.Read(
        HostCompiler.CreateOptionsProvider(HostCompiler.DefaultNamespace).GlobalOptions);
    Analyzer.Membership.TryCreate(input, options, options.IsGeneratorHost, default, out Analyzer.Membership membership)
        .ShouldBeTrue();
    Analyzer.MessageGraph graph = Analyzer.MessageGraphBuilder.Build(input, membership, default);

    HostCompiler.CreateDriver().RunGeneratorsAndUpdateCompilation(
        input, out Microsoft.CodeAnalysis.Compilation output, out ImmutableArray<Diagnostic> diagnostics);
    ManifestDocument manifest = new HostCompilation(output, diagnostics).Manifest();

    manifest.Membership.Order(StringComparer.Ordinal)
        .ShouldBe(graph.Membership.MemberAssemblies.Select(a => a.Name).Order(StringComparer.Ordinal));
    manifest.Requests.Select(r => (r.Request, r.Scope))
        .ShouldBe(graph.Requests.Select(r => (r.RequestType.ToDisplayString(), r.ScopeType?.ToDisplayString()))
            .OrderBy(binding => binding.Item1, StringComparer.Ordinal));
    manifest.Notifications.Select(n => (n.Notification, n.Scope))
        .ShouldBe(graph.NotificationScopes.Select(n => (n.NotificationType.ToDisplayString(), n.ScopeType?.ToDisplayString()))
            .OrderBy(binding => binding.Item1, StringComparer.Ordinal)
            .ThenBy(binding => binding.Item2, StringComparer.Ordinal));

    static string Describe(Diagnostic diagnostic) =>
        $"{diagnostic.Id} {diagnostic.Location.GetLineSpan()} {diagnostic.GetMessage()}";

    diagnostics.Select(Describe).Order(StringComparer.Ordinal)
        .ShouldBe(graph.Diagnostics.Select(Describe).Order(StringComparer.Ordinal));
    diagnostics.Select(d => d.Id).Order(StringComparer.Ordinal).ShouldBe(expectedDiagnostics);
    return manifest;
  }

  public static IEnumerable<object[]> Shapes()
  {
    foreach (string shape in ShapeSources.Keys)
    {
      yield return new object[] { shape };
    }
  }

  [Theory]
  [MemberData(nameof(Shapes))]
  public void Shape_CompilesCleanAndBindsEveryHandler(string shape)
  {
    ShapeSource row = ShapeSources[shape];

    HostCompilation host = HostCompiler.Compile("Shape" + shape, row.Source);

    Diagnostic[] problems = host.Diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ToArray();
    problems.ShouldBeEmpty(string.Join(Environment.NewLine, problems.Select(d => d.ToString())));
    ManifestDocument manifest = host.Manifest();
    manifest.Requests.Select(r => r.Request + " => " + r.Handler).OrderBy(b => b, StringComparer.Ordinal)
        .ShouldBe(row.Requests.OrderBy(b => b, StringComparer.Ordinal));
    manifest.Notifications.Select(n => n.Notification + " => " + string.Join(", ", n.Handlers))
        .OrderBy(b => b, StringComparer.Ordinal)
        .ShouldBe(row.Notifications.OrderBy(b => b, StringComparer.Ordinal));
  }
}
