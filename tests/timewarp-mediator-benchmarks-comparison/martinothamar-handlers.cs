#region Purpose
// Parallel Ping/Pong against martinothamar Mediator for an honest gap number.
#endregion

namespace MartinothamarBenchmarks;

public sealed class MartinPing : global::Mediator.IRequest<MartinPong>
{
  public string Message { get; set; } = "hi";
}

public sealed class MartinPong
{
  public string Message { get; set; } = string.Empty;
}

public sealed class MartinPingHandler : global::Mediator.IRequestHandler<MartinPing, MartinPong>
{
  public ValueTask<MartinPong> Handle(MartinPing request, CancellationToken cancellationToken)
  {
    return ValueTask.FromResult(new MartinPong { Message = request.Message });
  }
}