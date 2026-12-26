#region Purpose
// One host with ClientPipeline and ServerPipeline: disjoint handlers, behaviors, and ISender<TScope>.
#endregion

internal static class Program
{
  private static async Task<int> Main()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    serviceCollection.AddGeneratedMediator<ClientPipeline>();
    serviceCollection.AddGeneratedMediator<ServerPipeline>();
    ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    IServiceProvider scopedServiceProvider = serviceScope.ServiceProvider;

    ISender unscopedSender = scopedServiceProvider.GetRequiredService<ISender>();
    ISender<ClientPipeline> clientSender = scopedServiceProvider.GetRequiredService<ISender<ClientPipeline>>();
    ISender<ServerPipeline> serverSender = scopedServiceProvider.GetRequiredService<ISender<ServerPipeline>>();

    string clientResult = await clientSender.Send(new ClientPing("hello"));
    string serverResult = await serverSender.Send(new ServerPing("hello"));

    bool clientMissed = false;
    try
    {
      await clientSender.Send((object) new ServerPing("nope"));
    }
    catch (NoHandlerException)
    {
      clientMissed = true;
    }

    bool unscopedMissed = false;
    try
    {
      await unscopedSender.Send((object) new ClientPing("nope"));
    }
    catch (NoHandlerException)
    {
      unscopedMissed = true;
    }

    if (clientResult != "client:hello"
        || serverResult != "server:hello"
        || !clientMissed
        || !unscopedMissed
        || !ClientStamp.Ran
        || !ServerStamp.Ran
        || ServerStamp.RanOnClient
        || ClientStamp.RanOnServer)
    {
      Console.Error.WriteLine($"client={clientResult}, server={serverResult}, clientMissed={clientMissed}, unscopedMissed={unscopedMissed}");
      Console.Error.WriteLine($"client stamp={ClientStamp.Ran}, server stamp={ServerStamp.Ran}, server on client={ServerStamp.RanOnClient}, client on server={ClientStamp.RanOnServer}");
      return 1;
    }

    Console.WriteLine(clientResult);
    Console.WriteLine(serverResult);
    return 0;
  }
}

public sealed class ClientPipeline
{
}

public sealed class ServerPipeline
{
}

[MediatorScope(typeof(ClientPipeline))]
public sealed class ClientPing : IRequest<string>
{
  public ClientPing(string message)
  {
    Message = message;
  }

  public string Message { get; }
}

[MediatorScope(typeof(ClientPipeline))]
public sealed class ClientPingHandler : IRequestHandler<ClientPing, string>
{
  public ValueTask<string> Handle(ClientPing request, CancellationToken cancellationToken)
  {
    return ValueTask.FromResult("client:" + request.Message);
  }
}

[MediatorScope(typeof(ServerPipeline))]
public sealed class ServerPing : IRequest<string>
{
  public ServerPing(string message)
  {
    Message = message;
  }

  public string Message { get; }
}

[MediatorScope(typeof(ServerPipeline))]
public sealed class ServerPingHandler : IRequestHandler<ServerPing, string>
{
  public ValueTask<string> Handle(ServerPing request, CancellationToken cancellationToken)
  {
    return ValueTask.FromResult("server:" + request.Message);
  }
}

public static class ClientStamp
{
  public static bool Ran { get; set; }

  public static bool RanOnServer { get; set; }
}

public static class ServerStamp
{
  public static bool Ran { get; set; }

  public static bool RanOnClient { get; set; }
}

public sealed class ClientStampBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
  {
    ClientStamp.Ran = true;
    if (request is ServerPing)
    {
      ClientStamp.RanOnServer = true;
    }

    return await next(request, cancellationToken).ConfigureAwait(false);
  }
}

public sealed class ServerStampBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
  {
    ServerStamp.Ran = true;
    if (request is ClientPing)
    {
      ServerStamp.RanOnClient = true;
    }

    return await next(request, cancellationToken).ConfigureAwait(false);
  }
}