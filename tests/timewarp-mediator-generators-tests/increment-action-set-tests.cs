#region Purpose
// State golden-file: IncrementActionSet + StateTransactionBehavior vs Reverse().Aggregate semantics.
#endregion

using GeneratedMediator = TimeWarp.Mediator.Generated.Mediator;

public class IncrementActionSetTests
{
  [Fact]
  public void GeneratedMediator_IsSealedAndImplementsIMediator()
  {
    typeof(GeneratedMediator).IsSealed.ShouldBeTrue();
    typeof(IMediator).IsAssignableFrom(typeof(GeneratedMediator)).ShouldBeTrue();
  }

  [Fact]
  public void Manifest_IsVersion2()
  {
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    MediatorManifest.Version.ShouldBe(2);
    manifestDocument.Version.ShouldBe(2);
    manifestDocument.Namespace.ShouldBe("TimeWarp.Mediator.Generated");
    manifestDocument.Membership.ShouldBe(new[] { "timewarp-mediator-generators-tests" });
    ManifestRequest incrementManifestRequest = manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.State.CounterState.IncrementActionSet.Action");
    incrementManifestRequest.Response.ShouldBe("TimeWarp.Mediator.Unit");
    incrementManifestRequest.Kind.ShouldBe("Action");
    incrementManifestRequest.Handler.ShouldBe("TimeWarp.Mediator.Generators.Tests.State.CounterState.IncrementActionSet.Handler");
    incrementManifestRequest.Scope.ShouldBeNull();
    MediatorManifest.Request(incrementManifestRequest.Request).Kind.ShouldBe(MediatorManifest.KindAction);
    MediatorManifest.Request(incrementManifestRequest.Request).Behaviors.ShouldBe(incrementManifestRequest.Behaviors.ToArray());
    GeneratedMediatorAttribute generatedMediatorAttribute = typeof(GeneratedMediator).Assembly
        .GetCustomAttributes<GeneratedMediatorAttribute>()
        .Single();
    generatedMediatorAttribute.MediatorType.ShouldBe(typeof(GeneratedMediator));
    incrementManifestRequest.Behaviors.ShouldContain(
        "TimeWarp.Mediator.Generators.Tests.State.StateTransactionBehavior<TimeWarp.Mediator.Generators.Tests.State.CounterState.IncrementActionSet.Action, TimeWarp.Mediator.Unit>");
  }

  [Fact]
  public async Task Increment_ClonesStateAndAddsAmount()
  {
    Fixture fixture = Fixture.Create();
    Guid originalGuid = fixture.CounterState.Guid;

    await fixture.FixtureMediator.Send(new CounterState.IncrementActionSet.Action(2));

    fixture.InMemoryStore.GetState<CounterState>().Count.ShouldBe(10);
    fixture.InMemoryStore.GetState<CounterState>().Guid.ShouldNotBe(originalGuid);
  }

  [Fact]
  public async Task Increment_SendObject_UsesGeneratedSwitch()
  {
    Fixture fixture = Fixture.Create();

    object? boxed = await fixture.FixtureMediator.Send((object) new CounterState.IncrementActionSet.Action(1));

    boxed.ShouldBe(Unit.Value);
    fixture.InMemoryStore.GetState<CounterState>().Count.ShouldBe(9);
  }

  [Fact]
  public async Task Increment_OnHandlerException_RestoresStateAndPublishes()
  {
    Fixture fixture = Fixture.Create();
    Guid originalGuid = fixture.CounterState.Guid;

    await fixture.FixtureMediator.Send(new CounterState.IncrementActionSet.Action(-1));

    CounterState counterState = fixture.InMemoryStore.GetState<CounterState>();
    counterState.Count.ShouldBe(8);
    counterState.Guid.ShouldBe(originalGuid);
    fixture.RecordingExceptionHandler.Notifications.Count.ShouldBe(1);
    fixture.RecordingExceptionHandler.Notifications[0].Exception.ShouldBeOfType<InvalidOperationException>();
  }

  [Fact]
  public async Task Increment_ShortCircuit_SkipsHandler()
  {
    Fixture fixture = Fixture.Create();
    ShortCircuitBehavior<CounterState.IncrementActionSet.Action, Unit>.ShortCircuit = true;
    try
    {
      await fixture.FixtureMediator.Send(new CounterState.IncrementActionSet.Action(5));
      fixture.InMemoryStore.GetState<CounterState>().Count.ShouldBe(8);
      PipelineLog.Events.ShouldContain("short-circuit");
      PipelineLog.Events.ShouldNotContain("handler");
    }
    finally
    {
      ShortCircuitBehavior<CounterState.IncrementActionSet.Action, Unit>.ShortCircuit = false;
    }
  }

  [Fact]
  public async Task PipelineOrder_MatchesReverseAggregate()
  {
    Fixture fixture = Fixture.Create();
    PipelineLog.Clear();
    string generated = await fixture.FixtureMediator.Send(new Ping { Message = "hi" });
    string[] generatedOrder = PipelineLog.Events.ToArray();

    generated.ShouldBe("hi-pong");
    generatedOrder.ShouldBe(new[] { "outer-before", "inner-before", "handler", "inner-after", "outer-after" });
  }

  [Fact]
  public async Task ReentrantSend_UsesInjectableISender()
  {
    Fixture fixture = Fixture.Create();
    int result = await fixture.FixtureMediator.Send(new ReentrantAction { Value = 0 });
    result.ShouldBe(2);
  }

  [Fact]
  public async Task UnknownObject_ThrowsNoHandlerException()
  {
    Fixture fixture = Fixture.Create();
    await Should.ThrowAsync<NoHandlerException>(async () => await fixture.FixtureMediator.Send(new object()));
  }

  [Fact]
  public void UnitOnlyBehavior_ClosesOntoUnitRequestsOnly()
  {
    ManifestDocument manifestDocument = ManifestDocument.Parse(MediatorManifest.Json);
    foreach (ManifestRequest manifestRequest in manifestDocument.Requests)
    {
      string unitOnly = "TimeWarp.Mediator.Generators.Tests.State.UnitOnlyBehavior<" + manifestRequest.Request + ">";
      if (manifestRequest.Response == "TimeWarp.Mediator.Unit" && manifestRequest.Scope is null)
      {
        manifestRequest.Behaviors.ShouldContain(unitOnly);
      }
      else
      {
        manifestRequest.Behaviors.ShouldNotContain(b => b.StartsWith("TimeWarp.Mediator.Generators.Tests.State.UnitOnlyBehavior<", StringComparison.Ordinal));
      }
    }

    manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.State.Ping").Response.ShouldBe("string");
    manifestDocument.Request("TimeWarp.Mediator.Generators.Tests.State.Ping").Kind.ShouldBe("Request");
  }

  private sealed class Fixture
  {
    private Fixture(
        IServiceScope serviceScope,
        GeneratedMediator generatedMediator,
        InMemoryStore inMemoryStore,
        CounterState counterState,
        RecordingExceptionHandler recordingExceptionHandler)
    {
      ServiceScope = serviceScope;
      FixtureMediator = generatedMediator;
      InMemoryStore = inMemoryStore;
      CounterState = counterState;
      RecordingExceptionHandler = recordingExceptionHandler;
    }

    public IServiceScope ServiceScope { get; }

    public GeneratedMediator FixtureMediator { get; }

    public InMemoryStore InMemoryStore { get; }

    public CounterState CounterState { get; }

    public RecordingExceptionHandler RecordingExceptionHandler { get; }

    public static Fixture Create()
    {
      PipelineLog.Clear();
      InMemoryStore inMemoryStore = new();
      CounterState counterState = new() { Count = 8 };
      inMemoryStore.SetState(counterState);

      ServiceCollection serviceCollection = new();
      serviceCollection.AddGeneratedMediator();
      serviceCollection.AddSingleton<IStore>(inMemoryStore);
      ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
      IServiceScope serviceScope = serviceProvider.CreateScope();
      IServiceProvider scopedServiceProvider = serviceScope.ServiceProvider;
      GeneratedMediator generatedMediator = scopedServiceProvider.GetRequiredService<GeneratedMediator>();
      counterState.Sender = generatedMediator;
      RecordingExceptionHandler recordingExceptionHandler = scopedServiceProvider.GetRequiredService<RecordingExceptionHandler>();
      return new Fixture(serviceScope, generatedMediator, inMemoryStore, counterState, recordingExceptionHandler);
    }
  }
}