#region Purpose
// Named pipelines: disjoint dispatch tables, behaviors, re-entrancy, and MS.DI resolution.
#endregion

public class ScopedPipelineTests
{
  [Fact]
  public async Task ClientSender_DispatchesClientPingAndClientBehavior()
  {
    Fixture fixture = Fixture.Create();

    string result = await fixture.ClientSender.Send(new ClientPing { Message = "hi" });

    result.ShouldBe("client:hi");
    ClientStampBehavior<ClientPing, string>.Events.ShouldContain("client-stamp");
    ServerStampBehavior<ServerPing, string>.Events.ShouldBeEmpty();
  }

  [Fact]
  public async Task ServerSender_DispatchesServerPingAndServerBehavior()
  {
    Fixture fixture = Fixture.Create();

    string result = await fixture.ServerSender.Send(new ServerPing { Message = "hi" });

    result.ShouldBe("server:hi");
    ServerStampBehavior<ServerPing, string>.Events.ShouldContain("server-stamp");
    ClientStampBehavior<ClientPing, string>.Events.ShouldBeEmpty();
  }

  [Fact]
  public async Task ClientSender_ObjectSendOfServerPing_ThrowsNoHandlerException()
  {
    Fixture fixture = Fixture.Create();

    NoHandlerException noHandlerException = await Should.ThrowAsync<NoHandlerException>(
        async () => await fixture.ClientSender.Send((object) new ServerPing { Message = "nope" }));
    noHandlerException.RequestType.ShouldBe(typeof(ServerPing));
    noHandlerException.Message.ShouldContain(typeof(ClientPipeline).ToString());
    noHandlerException.Message.ShouldContain("different pipeline");
    noHandlerException.Message.ShouldContain("MediatorAssembly");
    noHandlerException.Message.ShouldContain("GeneratedRequestPattern");
  }

  [Fact]
  public async Task UnscopedSender_ObjectSendOfClientPing_ThrowsNoHandlerException()
  {
    Fixture fixture = Fixture.Create();

    await Should.ThrowAsync<NoHandlerException>(
        async () => await fixture.UnscopedSender.Send((object) new ClientPing { Message = "nope" }));
  }

  [Fact]
  public void ClientSender_HasMonomorphicClientPing_NotServerPing()
  {
    MethodInfo[] methods = typeof(Sender_ClientPipeline).GetMethods(BindingFlags.Public | BindingFlags.Instance);
    methods.Any(methodInfo => IsMonomorphicSend(methodInfo, typeof(ClientPing))).ShouldBeTrue();
    methods.Any(methodInfo => IsMonomorphicSend(methodInfo, typeof(ServerPing))).ShouldBeFalse();
  }

  [Fact]
  public async Task ReentrantScopedSend_StaysInClientPipeline()
  {
    Fixture fixture = Fixture.Create();

    int result = await fixture.ClientSender.Send(new ClientReentrant { Value = 0 });

    result.ShouldBe(2);
    ClientStampBehavior<ClientReentrant, int>.Events.Count.ShouldBeGreaterThanOrEqualTo(2);
  }

  [Fact]
  public async Task ClientPublisher_DoesNotInvokeServerNotificationHandlers()
  {
    Fixture fixture = Fixture.Create();
    ClientNoteHandler.Count = 0;
    ServerNoteHandler.Count = 0;

    await fixture.ClientPublisher.Publish(new ClientNote());
    await fixture.ServerPublisher.Publish(new ServerNote());

    ClientNoteHandler.Count.ShouldBe(1);
    ServerNoteHandler.Count.ShouldBe(1);

    await fixture.ClientPublisher.Publish((object) new ServerNote());
    ServerNoteHandler.Count.ShouldBe(1);
  }

  [Fact]
  public void Di_ResolvesScopedSendersIndependentlyOfUnscoped()
  {
    Fixture fixture = Fixture.Create();

    fixture.ClientSender.ShouldNotBeSameAs(fixture.UnscopedSender);
    fixture.ServerSender.ShouldNotBeSameAs(fixture.UnscopedSender);
    fixture.ClientSender.ShouldNotBeSameAs(fixture.ServerSender);
    fixture.ClientSender.ShouldBeOfType<Sender_ClientPipeline>();
    fixture.ServerSender.ShouldBeOfType<Sender_ServerPipeline>();
  }

  [Fact]
  public void Manifest_RecordsScopedRequests()
  {
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    ManifestRequest clientManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Pipelines.ClientPing");
    clientManifestRequest.Scope.ShouldBe("TimeWarp.Mediator.Generators.Tests.Pipelines.ClientPipeline");
    clientManifestRequest.Behaviors.ShouldBe(new[]
    {
            "TimeWarp.Mediator.Generators.Tests.Pipelines.ClientStampBehavior<TimeWarp.Mediator.Generators.Tests.Pipelines.ClientPing, string>",
        });
    ManifestRequest serverManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.Pipelines.ServerPing");
    serverManifestRequest.Scope.ShouldBe("TimeWarp.Mediator.Generators.Tests.Pipelines.ServerPipeline");
    serverManifestRequest.Behaviors.ShouldBe(new[]
    {
            "TimeWarp.Mediator.Generators.Tests.Pipelines.ServerStampBehavior<TimeWarp.Mediator.Generators.Tests.Pipelines.ServerPing, string>",
        });
    manifestDocument.Notification("TimeWarp.Mediator.Generators.Tests.Pipelines.ClientNote").Scope
        .ShouldBe("TimeWarp.Mediator.Generators.Tests.Pipelines.ClientPipeline");
    manifestDocument.Notification("TimeWarp.Mediator.Generators.Tests.Pipelines.ServerNote").Scope
        .ShouldBe("TimeWarp.Mediator.Generators.Tests.Pipelines.ServerPipeline");
  }

  private static bool IsMonomorphicSend(MethodInfo methodInfo, System.Type requestType)
  {
    if (methodInfo.Name != "Send" || methodInfo.IsGenericMethod)
    {
      return false;
    }

    ParameterInfo[] parameters = methodInfo.GetParameters();
    return parameters.Length >= 1 && parameters[0].ParameterType == requestType;
  }

  private sealed class Fixture
  {
    private Fixture(
        ISender unscopedSender,
        ISender<ClientPipeline> clientSender,
        ISender<ServerPipeline> serverSender,
        IPublisher<ClientPipeline> clientPublisher,
        IPublisher<ServerPipeline> serverPublisher)
    {
      UnscopedSender = unscopedSender;
      ClientSender = clientSender;
      ServerSender = serverSender;
      ClientPublisher = clientPublisher;
      ServerPublisher = serverPublisher;
    }

    public ISender UnscopedSender { get; }

    public ISender<ClientPipeline> ClientSender { get; }

    public ISender<ServerPipeline> ServerSender { get; }

    public IPublisher<ClientPipeline> ClientPublisher { get; }

    public IPublisher<ServerPipeline> ServerPublisher { get; }

    public static Fixture Create()
    {
      ClientStampBehavior<ClientPing, string>.Events.Clear();
      ClientStampBehavior<ClientReentrant, int>.Events.Clear();
      ServerStampBehavior<ServerPing, string>.Events.Clear();
      ClientNoteHandler.Count = 0;
      ServerNoteHandler.Count = 0;

      ServiceCollection serviceCollection = new();
      serviceCollection.AddGeneratedMediator();
      serviceCollection.AddGeneratedMediator<ClientPipeline>();
      serviceCollection.AddGeneratedMediator<ServerPipeline>();
      ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
      IServiceScope serviceScope = serviceProvider.CreateScope();
      IServiceProvider scopedServiceProvider = serviceScope.ServiceProvider;
      return new Fixture(
          scopedServiceProvider.GetRequiredService<ISender>(),
          scopedServiceProvider.GetRequiredService<ISender<ClientPipeline>>(),
          scopedServiceProvider.GetRequiredService<ISender<ServerPipeline>>(),
          scopedServiceProvider.GetRequiredService<IPublisher<ClientPipeline>>(),
          scopedServiceProvider.GetRequiredService<IPublisher<ServerPipeline>>());
    }
  }
}