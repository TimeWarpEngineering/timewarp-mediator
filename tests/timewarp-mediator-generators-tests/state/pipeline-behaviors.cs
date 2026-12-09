#region Purpose
// Tracking and short-circuit behaviors that prove generated order matches Reverse().Aggregate.
#endregion

#region Design
// PipelineLog is per async flow, not process-wide: every unscoped send runs the global tracking
// behaviors, so a static list would couple test classes by execution order. Clear() (synchronous)
// starts a fresh log for the calling test; behaviors awaited from that test then write into it.
#endregion

namespace TimeWarp.Mediator.Generators.Tests.State;

public static class PipelineLog
{
  private static readonly AsyncLocal<List<string>?> CurrentAsyncLocal = new();

  public static List<string> Events => CurrentAsyncLocal.Value ??= new List<string>();

  public static void Clear()
  {
    CurrentAsyncLocal.Value = new List<string>();
  }
}

public sealed class OuterTrackingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
  {
    PipelineLog.Events.Add("outer-before");
    TResponse response = await next(request, cancellationToken).ConfigureAwait(false);
    PipelineLog.Events.Add("outer-after");
    return response;
  }
}

public sealed class InnerTrackingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
  {
    PipelineLog.Events.Add("inner-before");
    TResponse response = await next(request, cancellationToken).ConfigureAwait(false);
    PipelineLog.Events.Add("inner-after");
    return response;
  }
}

public sealed class ShortCircuitBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IAction
{
  public static bool ShortCircuit { get; set; }

  public ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
  {
    if (ShortCircuit)
    {
      PipelineLog.Events.Add("short-circuit");
      return ValueTask.FromResult(default(TResponse)!);
    }

    return next(request, cancellationToken);
  }
}

public sealed class UnitOnlyBehavior<TRequest> : IPipelineBehavior<TRequest, Unit>
    where TRequest : notnull
{
  public ValueTask<Unit> Handle(TRequest request, MessageHandlerDelegate<TRequest, Unit> next, CancellationToken cancellationToken)
  {
    return next(request, cancellationToken);
  }
}

public sealed class Ping : IRequest<string>
{
  public string Message { get; set; } = string.Empty;
}

public sealed class PingHandler : IRequestHandler<Ping, string>
{
  public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken)
  {
    PipelineLog.Events.Add("handler");
    return ValueTask.FromResult(request.Message + "-pong");
  }
}

public sealed class ReentrantAction : IRequest<int>
{
  public int Value { get; set; }
}

public sealed class ReentrantHandler : IRequestHandler<ReentrantAction, int>
{
  private readonly ISender Sender;

  public ReentrantHandler(ISender sender)
  {
    Sender = sender;
  }

  public async ValueTask<int> Handle(ReentrantAction request, CancellationToken cancellationToken)
  {
    if (request.Value == 0)
    {
      int inner = await Sender.Send(new ReentrantAction { Value = 1 }, cancellationToken).ConfigureAwait(false);
      return inner + 1;
    }

    return request.Value;
  }
}