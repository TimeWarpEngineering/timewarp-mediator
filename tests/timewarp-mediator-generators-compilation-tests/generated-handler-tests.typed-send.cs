#region Purpose
// Check typed Send against the generated dispatcher after all generators have run.
#endregion

namespace TimeWarp.Mediator.Generators.Compilation.Tests;

public sealed partial class GeneratedHandlerTests
{
  private const string SendPing = """
      using TimeWarp.Mediator;
      public static class Caller
      {
          public static void Go(ISender sender) => sender.Send(new Ping());
      }
      """;

  private const string Peer = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        public sealed class Ping : IRequest<int> { }
        public class Handler : IRequestHandler<Ping, int>
        {
            public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => default;
        }
        """;
  private const string Pattern = """
      [GeneratedRequestPattern("Ping", "Handler", "TimeWarp.Mediator.IRequest<System.Int32>", typeof(Contract))]
      public sealed partial class Contract { }
      """;

  [Fact]
  public void TypedSend_InvalidPattern_ReportsOnlyTwm013()
  {
    string source = SendPing + "\n" + Pattern.Replace("Ping", "{Unknown}", StringComparison.Ordinal);
    HostCompilation host = HostCompiler.Compile("InvalidPattern", source, new SourceOutputHandler(Peer));

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM013");
  }

  [Fact]
  public void TypedSend_ConflictingPatterns_ReportsOnlyTwm002()
  {
    string source = SendPing + "\n" + Pattern + "\n" + Pattern.Replace("Handler", "OtherHandler", StringComparison.Ordinal);
    HostCompilation host = HostCompiler.Compile(
        "DuplicatePattern", source, new SourceOutputHandler(Peer + "\npublic sealed class OtherHandler : Handler { }"));

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM002");
  }

  [Fact]
  public async Task TypedSend_PatternAddedBeforeDispatcherRefresh_ClearsTwm014()
  {
    const string name = "StaleHost";
    HostCompilation host = HostCompiler.Compile(name, SendPing, new SourceOutputHandler(Peer));
    host.Diagnostics.ShouldContain(d => d.Id == "TWM014");

    SyntaxTree original = host.Compilation.SyntaxTrees.Single(tree => tree.FilePath.Length == 0);
    SyntaxTree updated = CSharpSyntaxTree.ParseText(SendPing + "\n" + Pattern, HostCompiler.ParseOptions);
    AnalyzerOptions options = new(ImmutableArray<AdditionalText>.Empty,
        HostCompiler.CreateOptionsProvider(HostCompiler.DefaultNamespace, name));
    ImmutableArray<Diagnostic> diagnostics = await host.Compilation.ReplaceSyntaxTree(original, updated)
        .WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new TimeWarp.Mediator.Analyzers.RequestHandlerAnalyzer()), options)
        .GetAnalyzerDiagnosticsAsync();

    diagnostics.ShouldBeEmpty();
  }

  [Fact]
  public void TypedSend_UnmarkedAssembly_ReportsAtInvocation()
  {
    MetadataReference library = HostCompiler.CompileLibrary(
        "Unmarked", "public sealed class Ping : TimeWarp.Mediator.IRequest<int> { }");
    HostCompilation host = HostCompiler.Compile("UnmarkedHost", SendPing, library);

    Diagnostic error = host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem();
    error.Id.ShouldBe("TWM014");
    error.Location.SourceTree!.GetText().ToString(error.Location.SourceSpan).ShouldBe("sender.Send(new Ping())");
  }

  [Fact]
  public void TypedSend_UndeclaredPeerRequestAndHandler_AreAbsentFromDispatcher()
  {
    HostCompilation host = HostCompiler.Compile("PeerHost", SendPing, new SourceOutputHandler(Peer));

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM014");
  }

  [Fact]
  public void TypedSend_MissingHandler_ReportsOnlyTwm001()
  {
    HostCompilation host = HostCompiler.Compile("MissingHost", SendPing + "\npublic sealed class Ping : IRequest<int> { }");

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM001");
  }
}
