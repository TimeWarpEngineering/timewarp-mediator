extern alias scopedmartin;

#region Purpose
// Compares generated interface and concrete Send, scoped send, publish, State and
// Architecture pipelines, martinothamar, and MediatR.
#endregion

#region Design
// Each external row names its TimeWarp pair in a comment. MartinothamarGenerated keeps
// that generator's default Singleton. Forcing Transient made the held instance about
// five times slower on .NET 10 (task 020), which is not the path their users run. TimeWarp stays
// transient; the benchmark resolves it once. The scoped row is the lifetime-aligned
// pair and lives in another compilation because that generator emits one
// ServiceLifetime.
// Pairs: TimeWarpGeneratedMonomorphicSend and TimeWarpGeneratedInterfaceSend pair with
// MartinothamarGenerated (singleton mediator, equivalent Ping and handler body).
// TimeWarpGeneratedScopedSend pairs with MartinothamarScopedSend; both handlers take
// BenchmarkPeers.ScopeToken. MediatRSend is the reference for TimeWarpGeneratedInterfaceSend
// on the same Ping; MediatR 15.0.0 returns Task and needs ILoggerFactory registered before
// it constructs its mediator. The martinothamar Assemblies option limits that generator to
// MartinPing, because an empty value means every referenced assembly, which would emit the
// extern-aliased satellite handlers.
#endregion

namespace MediatorBenchmarks;

[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 8)]
public class DispatchBenchmarks
{
  private TimeWarp.Mediator.Generated.Mediator GeneratedMediator = null!;
  private IServiceScopeFactory ServiceScopeFactory = null!;
  private ISender<ManyRequests> ManySender = null!;
  private readonly Request100 LastRequest100 = new();
  private ISender GeneratedSender = null!;
  private ISender<ClientPipeline> ScopedSender = null!;
  private IPublisher Publisher = null!;
  private IPublisher<ClientPipeline> ScopedPublisher = null!;
  private global::Mediator.IMediator MartinothamarMediator = null!;
  private global::Mediator.IMediator MartinScopedMediator = null!;
  private IServiceScope MartinScopedServiceScope = null!;
  private MediatR.IMediator MediatRMediator = null!;
  private readonly Nop RequestNop = new();
  private readonly Ping RequestPing = new() { Message = "hi" };
  private readonly ScopedPing RequestScopedPing = new() { Message = "hi" };
  private readonly Pinged NotificationPinged = new();
  private readonly ClientPinged NotificationClientPinged = new();
  private readonly Increment RequestIncrement = new();
  private readonly UpdateProfile RequestUpdateProfile = new();
  private readonly MartinPing RequestMartinPing = new() { Message = "hi" };
  private readonly scopedmartin::MartinothamarScopedBenchmarks.MartinScopedPing RequestMartinScopedPing = new() { Message = "hi" };

  [GlobalSetup]
  public void Setup()
  {
    ServiceCollection generatedServiceCollection = new();
    generatedServiceCollection.AddScoped<scopedmartin::BenchmarkPeers.ScopeToken>();
    generatedServiceCollection.AddGeneratedMediator();
    generatedServiceCollection.AddGeneratedMediator<ClientPipeline>();
    generatedServiceCollection.AddGeneratedMediator<ManyRequests>();
    IServiceProvider generatedServiceProvider = generatedServiceCollection.BuildServiceProvider().CreateScope().ServiceProvider;
    GeneratedMediator = generatedServiceProvider.GetRequiredService<TimeWarp.Mediator.Generated.Mediator>();

    ServiceScopeFactory = generatedServiceProvider.GetRequiredService<IServiceScopeFactory>();
    ManySender = generatedServiceProvider.GetRequiredService<ISender<ManyRequests>>();
    GeneratedSender = generatedServiceProvider.GetRequiredService<ISender>();
    ScopedSender = generatedServiceProvider.GetRequiredService<ISender<ClientPipeline>>();
    Publisher = generatedServiceProvider.GetRequiredService<IPublisher>();
    ScopedPublisher = generatedServiceProvider.GetRequiredService<IPublisher<ClientPipeline>>();

    ServiceCollection martinServiceCollection = new();
    martinServiceCollection.AddMediator(mediatorOptions =>
    {
      mediatorOptions.Assemblies = [typeof(MartinPing)];
    });
    MartinothamarMediator = martinServiceCollection.BuildServiceProvider().GetRequiredService<global::Mediator.IMediator>();

    ServiceCollection martinScopedServiceCollection = new();
    scopedmartin::MartinothamarScopedBenchmarks.MartinScopedRegistration.Add(martinScopedServiceCollection);
    MartinScopedServiceScope = martinScopedServiceCollection.BuildServiceProvider().CreateScope();
    MartinScopedMediator = MartinScopedServiceScope.ServiceProvider.GetRequiredService<global::Mediator.IMediator>();

    ServiceCollection mediatRServiceCollection = new();
    mediatRServiceCollection.AddLogging();
    mediatRServiceCollection.AddMediatR(mediatRServiceConfiguration => mediatRServiceConfiguration.RegisterServicesFromAssemblyContaining<MediatRPingHandler>());
    MediatRMediator = mediatRServiceCollection.BuildServiceProvider().GetRequiredService<MediatR.IMediator>();
  }

  [Benchmark]
  public ValueTask<Pong> TimeWarpGeneratedMonomorphicSend()
  {
    return GeneratedMediator.Send(RequestPing);
  }

  [Benchmark(Baseline = true)]
  public ValueTask<Pong> TimeWarpGeneratedInterfaceSend()
  {
    return GeneratedSender.Send(RequestPing);
  }

  [Benchmark]
  public ValueTask<object?> TimeWarpGeneratedObjectSend()
  {
    return GeneratedSender.Send((object)RequestPing);
  }

  [Benchmark]
  public ValueTask TimeWarpGeneratedInterfaceSendUnit()
  {
    return GeneratedSender.Send(RequestNop);
  }

  [Benchmark]
  public ValueTask<Unit> TimeWarpGeneratedMonomorphicSendUnit()
  {
    return GeneratedMediator.Send(RequestNop);
  }

  [Benchmark]
  public ValueTask<Pong> TimeWarpGeneratedScopedSend()
  {
    return ScopedSender.Send(RequestScopedPing);
  }

  [Benchmark]
  public ValueTask TimeWarpGeneratedInterfacePublish()
  {
    return Publisher.Publish(NotificationPinged);
  }

  [Benchmark]
  public ValueTask TimeWarpGeneratedScopedPublish()
  {
    return ScopedPublisher.Publish(NotificationClientPinged);
  }

  [Benchmark]
  public ValueTask<int> TimeWarpGeneratedManyRequests()
  {
    return ManySender.Send(LastRequest100);
  }

  [Benchmark]
  public async ValueTask TimeWarpGeneratedOneSendPerScope()
  {
    using IServiceScope serviceScope = ServiceScopeFactory.CreateScope();
    ISender<ClientPipeline> sender = serviceScope.ServiceProvider.GetRequiredService<ISender<ClientPipeline>>();
    await sender.Send(RequestIncrement).ConfigureAwait(false);
  }

  [Benchmark]
  public ValueTask TimeWarpGeneratedStatePipeline()
  {
    return ScopedSender.Send(RequestIncrement);
  }

  [Benchmark]
  public ValueTask<OneOf<ProfileResponse, ProblemDetails>> TimeWarpGeneratedArchitectureSend()
  {
    return GeneratedSender.Send(RequestUpdateProfile);
  }

  [Benchmark]
  public ValueTask<MartinPong> MartinothamarGenerated()
  {
    return MartinothamarMediator.Send(RequestMartinPing);
  }

  [Benchmark]
  public ValueTask<scopedmartin::MartinothamarScopedBenchmarks.MartinScopedPong> MartinothamarScopedSend()
  {
    return MartinScopedMediator.Send(RequestMartinScopedPing);
  }

  [Benchmark]
  public Task<Pong> MediatRSend()
  {
    return MediatRMediator.Send(RequestPing);
  }
}
