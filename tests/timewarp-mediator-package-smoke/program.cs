#region Purpose
// Outside-consumer smoke for the two packed nupkgs: TimeWarp.Mediator and TimeWarp.Mediator.Generators.
#endregion
#region Design
// dev pack runs the consumer against fresh packages and checks for package-pong.
// A second build scopes SmokePing and its handler but keeps the unscoped sender.
// Only a working packed analyzer rejects that send with TWM004.
#endregion

using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;

[assembly: MediatorBehavior(typeof(SmokeBehavior<,>))]

ServiceCollection services = new();
services.AddGeneratedMediator();
using ServiceProvider provider = services.BuildServiceProvider();
using IServiceScope scope = provider.CreateScope();

ISender sender = scope.ServiceProvider.GetRequiredService<ISender>();
string reply = await sender.Send(new SmokePing("package"));
if (reply != "package-pong")
{
  await Console.Error.WriteLineAsync($"Unexpected reply: {reply}");
  return 1;
}

using JsonDocument manifest = JsonDocument.Parse(MediatorManifest.Json);
JsonElement root = manifest.RootElement;
JsonElement entry = root.GetProperty("requests").EnumerateArray()
    .Single(request => request.GetProperty("request").GetString() == typeof(SmokePing).FullName);
if (entry.GetProperty("kind").GetString() != "Request" || entry.GetProperty("response").GetString() != "string")
{
  await Console.Error.WriteLineAsync($"Unexpected manifest entry: {entry}");
  return 1;
}

string? assemblyName = typeof(SmokePing).Assembly.GetName().Name;
if (!root.GetProperty("membership").EnumerateArray().Any(member => member.GetString() == assemblyName))
{
  await Console.Error.WriteLineAsync($"Host '{assemblyName}' is not a manifest member: {MediatorManifest.Json}");
  return 1;
}

if (!entry.GetProperty("behaviors").EnumerateArray().Any(behavior => behavior.GetString() == "SmokeBehavior<SmokePing, string>"))
{
  await Console.Error.WriteLineAsync("Host behavior SmokeBehavior<SmokePing, string> was not woven.");
  return 1;
}

Console.WriteLine($"package-smoke: {reply} via {typeof(Mediator).FullName}");
return 0;

#if WRONG_PIPELINE
public sealed class SmokePipeline { }

[MediatorScope(typeof(SmokePipeline))]
#endif
public sealed record SmokePing(string Message) : IRequest<string>;

#if WRONG_PIPELINE
[MediatorScope(typeof(SmokePipeline))]
#endif
public sealed class SmokePingHandler : IRequestHandler<SmokePing, string>
{
  public ValueTask<string> Handle(SmokePing request, CancellationToken cancellationToken) =>
      ValueTask.FromResult(request.Message + "-pong");
}

public sealed class SmokeBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
  public ValueTask<TResponse> Handle(
      TRequest request,
      MessageHandlerDelegate<TRequest, TResponse> next,
      CancellationToken cancellationToken) => next(request, cancellationToken);
}