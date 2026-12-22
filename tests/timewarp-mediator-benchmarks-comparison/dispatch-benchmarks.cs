extern alias scopedmartin;

#region Purpose
// Compares generated interface and concrete Send, scoped send, publish, State and
// Architecture pipelines, CallSiteInlining Dispatch_*, martinothamar, and MediatR.
#endregion

#region Design
// Each external row names its TimeWarp pair in a comment. MartinothamarGenerated keeps
// that generator's default Singleton. Forcing Transient made the held instance about
// five times slower on .NET 10 (task 020), which is not the path their users run. TimeWarp stays
// transient; the benchmark resolves it once. The scoped row is the lifetime-aligned
// pair and lives in another compilation because that generator emits one
// ServiceLifetime. MediatR is excluded from the PublishAot build (BENCHMARK_AOT).
// Pairs: TimeWarpGeneratedMonomorphicSend and TimeWarpGeneratedInterfaceSend pair with
// MartinothamarGenerated (transient mediator or ISender, same Ping, same handler body).
// TimeWarpGeneratedScopedSend pairs with MartinothamarScopedSend; both handlers take
// BenchmarkPeers.ScopeToken. MediatRSend is the reference for TimeWarpGeneratedInterfaceSend
// on the same Ping; MediatR 14.2.0 returns Task and needs ILoggerFactory registered before
// it constructs its mediator. The martinothamar Assemblies option limits that generator to
// MartinPing, because an empty value means every referenced assembly, which would emit the
// extern-aliased satellite handlers.
#endregion

namespace MediatorBenchmarks;

#if !BENCHMARK_AOT
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 8)]
#endif
public class DispatchBenchmarks
{
  private TimeWarp.Mediator.Generated.Mediator GeneratedMediator = null!;
  private IServiceProvider GeneratedServiceProvider = null!;
  private ISender GeneratedSender = null!;
  private ISender<ClientPipeline> ScopedSender = null!;
  private IPublisher Publisher = null!;
  private IPublisher<ClientPipeline> ScopedPublisher = null!;
  private global::Mediator.IMediator MartinothamarMediator = null!;
  private global::Mediator.IMediator MartinScopedMediator = null!;
  private IServiceScope MartinScopedServiceScope = null!;
#if !BENCHMARK_AOT
  private MediatR.IMediator MediatRMediator = null!;
#endif
  private readonly Nop RequestNop = new();
  private readonly Ping RequestPing = new() { Message = "hi" };
  private readonly ScopedPing RequestScopedPing = new() { Message = "hi" };
  private readonly Pinged NotificationPinged = new();
  private readonly ClientPinged NotificationClientPinged = new();
  private readonly Increment RequestIncrement = new();
  private readonly UpdateProfile RequestUpdateProfile = new();
  private readonly MartinPing RequestMartinPing = new() { Message = "hi" };
  private readonly scopedmartin::MartinothamarScopedBenchmarks.MartinScopedPing RequestMartinScopedPing = new() { Message = "hi" };

#if !BENCHMARK_AOT
  [GlobalSetup]
#endif
  public void Setup()
  {
    ServiceCollection generatedServiceCollection = new();
    generatedServiceCollection.AddScoped<scopedmartin::BenchmarkPeers.ScopeToken>();
    generatedServiceCollection.AddGeneratedMediator();
    generatedServiceCollection.AddGeneratedMediator<ClientPipeline>();
    GeneratedServiceProvider = generatedServiceCollection.BuildServiceProvider().CreateScope().ServiceProvider;
    GeneratedMediator = GeneratedServiceProvider.GetRequiredService<TimeWarp.Mediator.Generated.Mediator>();

    GeneratedSender = GeneratedServiceProvider.GetRequiredService<ISender>();
    ScopedSender = GeneratedServiceProvider.GetRequiredService<ISender<ClientPipeline>>();
    Publisher = GeneratedServiceProvider.GetRequiredService<IPublisher>();
    ScopedPublisher = GeneratedServiceProvider.GetRequiredService<IPublisher<ClientPipeline>>();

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

#if !BENCHMARK_AOT
    ServiceCollection mediatRServiceCollection = new();
    mediatRServiceCollection.AddLogging();
    mediatRServiceCollection.AddMediatR(mediatRServiceConfiguration => mediatRServiceConfiguration.RegisterServicesFromAssemblyContaining<MediatRPingHandler>());
    MediatRMediator = mediatRServiceCollection.BuildServiceProvider().GetRequiredService<MediatR.IMediator>();
#endif
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<Pong> TimeWarpGeneratedMonomorphicSend()
  {
    return GeneratedMediator.Send(RequestPing);
  }

#if !BENCHMARK_AOT
  [Benchmark(Baseline = true)]
#endif
  public ValueTask<Pong> TimeWarpGeneratedInterfaceSend()
  {
    return GeneratedSender.Send(RequestPing);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public Task<object?> TimeWarpGeneratedObjectSend()
  {
    return GeneratedSender.Send((object)RequestPing).AsTask();
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask TimeWarpGeneratedInterfaceSendUnit()
  {
    return GeneratedSender.Send(RequestNop);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<Unit> TimeWarpGeneratedMonomorphicSendUnit()
  {
    return GeneratedMediator.Send(RequestNop);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<Pong> TimeWarpCallSiteInliningPrototype()
  {
    return TimeWarp.Mediator.Generated.Mediator.Dispatch_global__MediatorBenchmarks_Ping(
        GeneratedServiceProvider,
        RequestPing,
        default);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<Pong> TimeWarpGeneratedScopedSend()
  {
    return ScopedSender.Send(RequestScopedPing);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask TimeWarpGeneratedInterfacePublish()
  {
    return Publisher.Publish(NotificationPinged);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask TimeWarpGeneratedScopedPublish()
  {
    return ScopedPublisher.Publish(NotificationClientPinged);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask TimeWarpGeneratedStatePipeline()
  {
    return ScopedSender.Send(RequestIncrement);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<OneOf<ProfileResponse, ProblemDetails>> TimeWarpGeneratedArchitectureSend()
  {
    return GeneratedSender.Send(RequestUpdateProfile);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<MartinPong> MartinothamarGenerated()
  {
    return MartinothamarMediator.Send(RequestMartinPing);
  }

#if !BENCHMARK_AOT
  [Benchmark]
#endif
  public ValueTask<scopedmartin::MartinothamarScopedBenchmarks.MartinScopedPong> MartinothamarScopedSend()
  {
    return MartinScopedMediator.Send(RequestMartinScopedPing);
  }

#if !BENCHMARK_AOT
  [Benchmark]
  public Task<Pong> MediatRSend()
  {
    return MediatRMediator.Send(RequestPing);
  }
#endif
}
