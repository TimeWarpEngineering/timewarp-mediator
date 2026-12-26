#region Purpose
// TWM003 for notifications and TWM004 receiver/argument hardening (013-010 G-14, G-18), plus descriptor metadata (G-17).
#endregion

namespace TimeWarp.Mediator.Analyzers.Tests;

public class SendScopeAnalyzerTests
{
  private const string Pipelines =
      """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        [assembly: MediatorAssembly]
        public sealed class ClientPipeline { }
        public sealed class ServerPipeline { }
        [MediatorScope(typeof(ClientPipeline))]
        public sealed class ClientPing : IRequest<string> { }
        [MediatorScope(typeof(ClientPipeline))]
        public sealed class ClientPingHandler : IRequestHandler<ClientPing, string>
        {
            public ValueTask<string> Handle(ClientPing request, CancellationToken cancellationToken) => ValueTask.FromResult("c");
        }
        [MediatorScope(typeof(ServerPipeline))]
        public sealed class ServerPing : IRequest<int> { }
        [MediatorScope(typeof(ServerPipeline))]
        public sealed class ServerPingHandler : IRequestHandler<ServerPing, int>
        {
            public ValueTask<int> Handle(ServerPing request, CancellationToken cancellationToken) => ValueTask.FromResult(2);
        }
        """;

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task Twm015_ReportsOnlyImplicitlyErasedNonMessages(bool generatorHost)
  {
    string source = Pipelines + """
        public sealed class Plain { }
        public struct Value { }
        public static class Caller
        {
            public static void Go(IMediator mediator, object erased)
            {
                mediator.Publish(new Plain());
                mediator.Send(new Value());
                mediator.Publish(erased);
                mediator.Send(erased);
                mediator.Publish((object)new Plain());
                mediator.Send((object)new Value());
                Publish(new Plain());
            }
            private static void Publish(object value) { }
        }
        """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source, generatorHost: generatorHost);
    diagnostics.Length.ShouldBe(2);
    diagnostics.ShouldAllBe(d => d.Id == "TWM015");
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("mediator.Publish(new Plain())");
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("mediator.Send(new Value())");
  }

  [Fact]
  public async Task Twm016_OnlyGeneratorHostReportsPublishWithHandlersExclusivelyElsewhere()
  {
    string source = Pipelines + """
        public class Note : INotification { }
        public sealed class Derived : Note { }
        public sealed class Unobserved : INotification { }
        [MediatorScope(typeof(ServerPipeline))]
        public sealed class Handler : INotificationHandler<Note>
        {
            public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
        }
        public static class Caller
        {
            public static void Go(IPublisher<ClientPipeline> client, IPublisher<ServerPipeline> server, IMediator mediator)
            {
                client.Publish(new Derived());
                mediator.Publish(new Note());
                server.Publish(new Derived());
                client.Publish(new Unobserved());
                client.Publish((object)new Note());
            }
        }
        """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source)).ShouldBeEmpty();
    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldBeEmpty();
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source, generatorHost: true);
    diagnostics.Length.ShouldBe(2);
    diagnostics.ShouldAllBe(d => d.Id == "TWM016");
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("client.Publish(new Derived())");
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("mediator.Publish(new Note())");

    string both = source + """
        [MediatorScope(typeof(ClientPipeline))]
        public sealed class ClientHandler : INotificationHandler<Note>
        {
            public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
        }
        """;
    Diagnostic remaining = (await AnalyzerTestHelper.GetDiagnosticsAsync(both, generatorHost: true)).ShouldHaveSingleItem();
    AnalyzerTestHelper.LocatedText(remaining).ShouldBe("mediator.Publish(new Note())");
  }

  [Fact]
  public async Task Twm016_InterfaceArgument_ReportsUnscopedHandlerUntilClientHasAMatch()
  {
    string source = Pipelines + """
        public sealed class Note : INotification { }
        public sealed class Handler : INotificationHandler<Note>
        {
            public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
        }
        public static class Caller
        {
            public static void Go(IPublisher<ClientPipeline> client, INotification notification)
            {
                client.Publish(notification);
                client.Publish(new Note());
            }
        }
        """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source, generatorHost: true);
    diagnostics.Length.ShouldBe(2);
    diagnostics.ShouldAllBe(d => d.Id == "TWM016" && d.GetMessage().Contains("unscoped", StringComparison.Ordinal));
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("client.Publish(notification)");
    diagnostics.Select(AnalyzerTestHelper.LocatedText).ShouldContain("client.Publish(new Note())");

    string both = source + """
        public sealed class ClientNote : INotification { }
        [MediatorScope(typeof(ClientPipeline))]
        public sealed class ClientHandler : INotificationHandler<ClientNote>
        {
            public ValueTask Handle(ClientNote notification, CancellationToken cancellationToken) => default;
        }
        """;
    Diagnostic remaining = (await AnalyzerTestHelper.GetDiagnosticsAsync(both, generatorHost: true)).ShouldHaveSingleItem();
    remaining.Id.ShouldBe("TWM016");
    AnalyzerTestHelper.LocatedText(remaining).ShouldBe("client.Publish(new Note())");
  }

  [Fact]
  public async Task Library_UnboundRequest_UsesDeclaredScope()
  {
    const string library = """
        using TimeWarp.Mediator;
        public sealed class Server { }
        [MediatorScope(typeof(Server))]
        public sealed class Ping : IRequest<int> { }
        """;
    const string source = """
        using TimeWarp.Mediator;
        [assembly: MediatorAssembly]
        public sealed class Client { }
        public static class Caller
        {
            public static void Go(ISender<Client> client, ISender<Server> server)
            {
                client.Send(new Ping());
                server.Send(new Ping());
            }
        }
        """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source, library: library);
    Diagnostic mismatch = diagnostics.ShouldHaveSingleItem();
    mismatch.Id.ShouldBe("TWM004");
    AnalyzerTestHelper.LocatedText(mismatch).ShouldBe("client.Send(new Ping())");
  }

  [Theory]
  [InlineData("")]
  [InlineData("namespace TimeWarp.Mediator.Generated { internal sealed class Mediator { } }")]
  public async Task GeneratorHost_AbsentOrStaleDispatcher_DoesNotRejectNewBinding(string dispatcher)
  {
    string source = Pipelines + """
        public static class Caller
        {
            public static void Go(ISender<ClientPipeline> client) => client.Send(new ClientPing());
        }
        """ + dispatcher;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, generatorHost: true)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm003_NotificationHandlerInAnotherPipeline_IsError()
  {
    const string source =
        """
            using System.Threading;
            using System.Threading.Tasks;
            using TimeWarp.Mediator;
            [assembly: MediatorAssembly]
            public sealed class ClientPipeline { }
            public sealed class ServerPipeline { }
            [MediatorScope(typeof(ClientPipeline))]
            public sealed class Note : INotification { }
            [MediatorScope(typeof(ServerPipeline))]
            public sealed class NoteHandler : INotificationHandler<Note>
            {
                public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
            }
            """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source);
    Diagnostic diagnostic = diagnostics.ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM003");
    diagnostic.GetMessage().ShouldContain("message 'Note'");
  }

  [Fact]
  public async Task Twm003_OnlyOneSideScoped_IsClean()
  {
    const string source =
        """
            using System.Threading;
            using System.Threading.Tasks;
            using TimeWarp.Mediator;
            [assembly: MediatorAssembly]
            public sealed class ClientPipeline { }
            public sealed class Ping : IRequest<int> { }
            [MediatorScope(typeof(ClientPipeline))]
            public sealed class PingHandler : IRequestHandler<Ping, int>
            {
                public ValueTask<int> Handle(Ping request, CancellationToken cancellationToken) => ValueTask.FromResult(1);
            }
            [MediatorScope(typeof(ClientPipeline))]
            public sealed class Note : INotification { }
            public sealed class NoteHandler : INotificationHandler<Note>
            {
                public ValueTask Handle(Note notification, CancellationToken cancellationToken) => default;
            }
            """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestHelper.GetDiagnosticsAsync(source);
    diagnostics.ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_WrongPipelineSendInGeneratedFile_IsError()
  {
    string source = "// <auto-generated/>\n" + Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(ISender<ClientPipeline> sender) => sender.Send(new ServerPing());
            }
            """;

    Diagnostic diagnostic = (await AnalyzerTestHelper.GetDiagnosticsAsync(source)).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM004");
    diagnostic.Severity.ShouldBe(DiagnosticSeverity.Error);
  }

  [Fact]
  public async Task Twm004_ConditionalAccessSend_IsError()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int>? Go(ISender<ClientPipeline>? sender) => sender?.Send(new ServerPing());
            }
            """;

    Diagnostic diagnostic = (await AnalyzerTestHelper.GetDiagnosticsAsync(source)).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM004");
    diagnostic.GetMessage().ShouldContain("'ISender<ClientPipeline>'");
  }

  [Fact]
  public async Task Twm004_ObjectSend_IsNotReported()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<object?> Go(ISender<ClientPipeline> sender) => sender.Send((object)new ServerPing());
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_UnrelatedMethodNamedSend_IsNotReported()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static Task<int> Send(this ISender<ClientPipeline> sender, ServerPing request) => Task.FromResult(0);
                public static Task<int> Go(ISender<ClientPipeline> sender, Outbox outbox)
                {
                    outbox.Send(new ServerPing());
                    return Use.Send(sender, new ServerPing());
                }
            }
            public sealed class Outbox
            {
                public void Send(ServerPing request) { }
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_UnscopedSenderWithScopedRequest_IsErrorInHost()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(IMediator mediator) => mediator.Send(new ServerPing());
            }
            """;

    Diagnostic diagnostic = (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM004");
    diagnostic.GetMessage().ShouldContain("'ServerPipeline'");
    diagnostic.GetMessage().ShouldContain("'ISender (unscoped)'");
  }

  [Fact]
  public async Task Twm004_UnscopedSenderWithScopedRequest_IsErrorInGeneratorHost()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(IMediator mediator) => mediator.Send(new ServerPing());
            }
            """;

    Diagnostic diagnostic = (await AnalyzerTestHelper.GetDiagnosticsAsync(source, generatorHost: true)).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM004");
  }

  [Fact]
  public async Task Twm004_UnscopedSenderWithScopedRequest_IsNotReportedInLibrary()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(ISender sender) => sender.Send(new ServerPing());
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_InterfaceTypedRequestOnlyInAnotherPipeline_IsErrorInHost()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(ISender<ClientPipeline> sender, IRequest<int> request) => sender.Send(request);
            }
            """;

    Diagnostic diagnostic = (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldHaveSingleItem();
    diagnostic.Id.ShouldBe("TWM004");
    diagnostic.GetMessage().ShouldContain("IRequest<int>");
    diagnostic.GetMessage().ShouldContain("'ServerPipeline'");
  }

  [Fact]
  public async Task Twm004_InterfaceTypedRequestWithAMatchInThePipeline_IsNotReported()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<string> Go(ISender<ClientPipeline> sender, IRequest<string> request) => sender.Send(request);
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_InterfaceTypedRequest_IsNotReportedInLibrary()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(ISender<ClientPipeline> sender, IRequest<int> request) => sender.Send(request);
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source)).ShouldBeEmpty();
  }

  [Fact]
  public async Task Twm004_MatchingScopedSend_IsClean()
  {
    string source = Pipelines +
        """
            public static class Use
            {
                public static ValueTask<int> Go(ISender<ServerPipeline> sender) => sender.Send(new ServerPing());
            }
            """;

    (await AnalyzerTestHelper.GetDiagnosticsAsync(source, isHost: true)).ShouldBeEmpty();
  }

  [Fact]
  public void Descriptors_HaveHelpLinks_AndCompilationEndTagsForEndActions()
  {
    RequestHandlerAnalyzer analyzer = new();

    foreach (DiagnosticDescriptor descriptor in analyzer.SupportedDiagnostics)
    {
      descriptor.HelpLinkUri.ShouldEndWith("diagnostics.md#" + descriptor.Id.ToLowerInvariant());
      bool compilationEnd = descriptor.CustomTags.Contains(WellKnownDiagnosticTags.CompilationEnd);
      compilationEnd.ShouldBe(descriptor.Id is not ("TWM004" or "TWM015" or "TWM016"), descriptor.Id);
    }
  }
}