#region Purpose
// A behavior may call next with a different request. The generated nested delegate must forward that instance.
#endregion

[assembly: MediatorBehavior(
  typeof(TimeWarp.Mediator.Generators.Tests.Replacement.LeafReplacementBehavior),
  Scope = typeof(TimeWarp.Mediator.Generators.Tests.Replacement.ReplacementPipeline))]
[assembly: MediatorBehavior(
  typeof(TimeWarp.Mediator.Generators.Tests.Replacement.ChainOuterBehavior),
  Scope = typeof(TimeWarp.Mediator.Generators.Tests.Replacement.ReplacementPipeline))]
[assembly: MediatorBehavior(
  typeof(TimeWarp.Mediator.Generators.Tests.Replacement.ChainInnerBehavior),
  1,
  Scope = typeof(TimeWarp.Mediator.Generators.Tests.Replacement.ReplacementPipeline))]

namespace TimeWarp.Mediator.Generators.Tests.Replacement;

public sealed class ReplacementPipeline
{
}

[MediatorScope(typeof(ReplacementPipeline))]
public sealed class LeafRequest : IRequest<string>
{
  public string Marker { get; set; } = string.Empty;
}

[MediatorScope(typeof(ReplacementPipeline))]
public sealed class LeafRequestHandler : IRequestHandler<LeafRequest, string>
{
  public static LeafRequest? ReceivedLeafRequest { get; set; }

  public ValueTask<string> Handle(LeafRequest request, CancellationToken cancellationToken)
  {
    ReceivedLeafRequest = request;
    return ValueTask.FromResult(request.Marker);
  }
}

public sealed class LeafReplacementBehavior : IPipelineBehavior<LeafRequest, string>
{
  public static LeafRequest ReplacementLeafRequest { get; } = new() { Marker = "replaced" };

  public ValueTask<string> Handle(
    LeafRequest request,
    MessageHandlerDelegate<LeafRequest, string> next,
    CancellationToken cancellationToken)
  {
    return next(ReplacementLeafRequest, cancellationToken);
  }
}

[MediatorScope(typeof(ReplacementPipeline))]
public sealed class ChainRequest : IRequest<string>
{
  public string Marker { get; set; } = string.Empty;
}

[MediatorScope(typeof(ReplacementPipeline))]
public sealed class ChainRequestHandler : IRequestHandler<ChainRequest, string>
{
  public static ChainRequest? ReceivedChainRequest { get; set; }

  public ValueTask<string> Handle(ChainRequest request, CancellationToken cancellationToken)
  {
    ReceivedChainRequest = request;
    return ValueTask.FromResult(request.Marker);
  }
}

public sealed class ChainOuterBehavior : IPipelineBehavior<ChainRequest, string>
{
  public static ChainRequest ReplacementChainRequest { get; } = new() { Marker = "replaced" };

  public ValueTask<string> Handle(
    ChainRequest request,
    MessageHandlerDelegate<ChainRequest, string> next,
    CancellationToken cancellationToken)
  {
    return next(ReplacementChainRequest, cancellationToken);
  }
}

public sealed class ChainInnerBehavior : IPipelineBehavior<ChainRequest, string>
{
  public static ChainRequest? SeenChainRequest { get; set; }

  public ValueTask<string> Handle(
    ChainRequest request,
    MessageHandlerDelegate<ChainRequest, string> next,
    CancellationToken cancellationToken)
  {
    SeenChainRequest = request;
    return next(request, cancellationToken);
  }
}

public class ReplacementRequestTests
{
  [Fact]
  public async Task SingleBehavior_ForwardsReplacementRequestToHandler()
  {
    LeafRequestHandler.ReceivedLeafRequest = null;
    LeafRequest originalLeafRequest = new() { Marker = "original" };

    string marker = await Send(originalLeafRequest);

    marker.ShouldBe("replaced");
    LeafRequestHandler.ReceivedLeafRequest.ShouldBeSameAs(LeafReplacementBehavior.ReplacementLeafRequest);
    LeafRequestHandler.ReceivedLeafRequest.ShouldNotBeSameAs(originalLeafRequest);
  }

  [Fact]
  public async Task TwoBehaviorChain_ForwardsReplacementThroughNestedDelegate()
  {
    ChainInnerBehavior.SeenChainRequest = null;
    ChainRequestHandler.ReceivedChainRequest = null;
    ChainRequest originalChainRequest = new() { Marker = "original" };

    string marker = await Send(originalChainRequest);

    marker.ShouldBe("replaced");
    ChainInnerBehavior.SeenChainRequest.ShouldBeSameAs(ChainOuterBehavior.ReplacementChainRequest);
    ChainRequestHandler.ReceivedChainRequest.ShouldBeSameAs(ChainOuterBehavior.ReplacementChainRequest);
    ChainRequestHandler.ReceivedChainRequest.ShouldNotBeSameAs(originalChainRequest);
  }

  private static async Task<string> Send<TRequest>(TRequest request)
    where TRequest : IRequest<string>
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    serviceCollection.AddGeneratedMediator<ReplacementPipeline>();
    using ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender<ReplacementPipeline> sender = serviceScope.ServiceProvider.GetRequiredService<ISender<ReplacementPipeline>>();
    return await sender.Send(request);
  }
}
