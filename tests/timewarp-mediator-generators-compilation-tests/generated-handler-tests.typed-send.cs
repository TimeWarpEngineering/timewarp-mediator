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
    const string emitted = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        public sealed class Ping : IRequest<int> { }
        public sealed class Handler : IRequestHandler<Ping, int>
        {
            public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => default;
        }
        """;
    HostCompilation host = HostCompiler.Compile("PeerHost", SendPing, new SourceOutputHandler(emitted));

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM014");
  }

  [Fact]
  public void TypedSend_MissingHandler_ReportsOnlyTwm001()
  {
    HostCompilation host = HostCompiler.Compile("MissingHost", SendPing + "\npublic sealed class Ping : IRequest<int> { }");

    host.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ShouldHaveSingleItem().Id.ShouldBe("TWM001");
  }
}
