#region Purpose
// NativeAOT host. The generated mediator takes IServiceProvider and weaves pipeline behaviors.
#endregion

[assembly: MediatorAssembly]
[assembly: MediatorBehavior(typeof(StampBehavior))]

internal static class Program
{
  private static async Task<int> Main()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    await using ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    IMediator mediator = serviceScope.ServiceProvider.GetRequiredService<IMediator>();

    Pong pong = await mediator.Send(new Ping("aot"));
    object? boxed = await mediator.Send((object)new Ping("switch"));
    Pinged pinged = new();
    await mediator.Publish(pinged);
    if (pinged.Handled != 1
        || StampBehavior.Runs != 2
        || pong.Message != "aot-pong"
        || boxed is not Pong boxedPong
        || boxedPong.Message != "switch-pong")
    {
      Console.Error.WriteLine($"ping={pong.Message}, boxed={(boxed as Pong)?.Message}, behavior runs={StampBehavior.Runs}, notifications={pinged.Handled}");
      return 1;
    }

    Console.WriteLine(pong.Message);
    return 0;
  }
}

public sealed class StampBehavior : IPipelineBehavior<Ping, Pong>
{
  public static int Runs;

  public ValueTask<Pong> Handle(
      Ping request,
      MessageHandlerDelegate<Ping, Pong> next,
      CancellationToken cancellationToken)
  {
    Runs++;
    return next(request, cancellationToken);
  }
}

public sealed class Ping : IRequest<Pong>
{
  public Ping(string message)
  {
    Message = message;
  }

  public string Message { get; }
}

public sealed class Pong
{
  public Pong(string message)
  {
    Message = message;
  }

  public string Message { get; }
}

public sealed class PingHandler : IRequestHandler<Ping, Pong>
{
  public ValueTask<Pong> Handle(Ping request, CancellationToken cancellationToken)
  {
    return ValueTask.FromResult(new Pong(request.Message + "-pong"));
  }
}

public sealed class Pinged : INotification
{
  public int Handled { get; set; }
}

public sealed class PingedHandler : INotificationHandler<Pinged>
{
  public ValueTask Handle(Pinged notification, CancellationToken cancellationToken)
  {
    notification.Handled++;
    return ValueTask.CompletedTask;
  }
}
