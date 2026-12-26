---
name: tw-mediator
description: Add and use TimeWarp.Mediator 15.0 - in-process request/response and notifications for .NET with one source-generated dispatcher. Use when adding TimeWarp.Mediator to a project, writing requests, handlers, notifications or pipeline behaviors, calling AddGeneratedMediator, setting up named pipelines (ISender<TScope>), reading MediatorManifest, naming a handler another generator emits, or fixing TWM diagnostics.
---

# TimeWarp.Mediator

In-process messaging for .NET. `ISender.Send` reaches one handler. `IPublisher.Publish`
reaches many handlers, sequentially. The dispatcher is source-generated. A host calls
`AddGeneratedMediator()`. Handlers and behaviors return `ValueTask`.

**Packages:** `TimeWarp.Mediator` (contracts, `GeneratedHandlerAttribute`, `GeneratedRequestPatternAttribute`, and TWM analyzer) and `TimeWarp.Mediator.Generators`.
**Repository:** https://github.com/TimeWarpEngineering/timewarp-mediator
**Docs this skill links instead of repeating:**
[architecture.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/architecture.md),
[diagnostics.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/diagnostics.md),
[m2-named-pipelines.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/m2-named-pipelines.md),
[migration.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/migration.md).

## 1. Dispatcher

| | 15.0 |
|---|---|
| Packages | `TimeWarp.Mediator` + `TimeWarp.Mediator.Generators` |
| Registration | `services.AddGeneratedMediator()` / `AddGeneratedMediator<TScope>()` from the generated namespace. The dispatcher is transient |
| Handler discovery | compile time, member assemblies only |
| Missing / duplicate handler | build error |
| Handler emitted by another generator | A `GeneratedHandlerAttribute`-derived attribute on the request. `HandlerTypeName` is relative to the containing type. An attribute in another assembly passes it as a constructor parameter named `handlerTypeName` (a default value is enough). A bad or missing name is TWM012 |
| Request and handler emitted by another generator | `[GeneratedRequestPattern(requestTypeName, handlerTypeName, requestInterfaceName, contracts)]` (or a derived attribute) on a source type. Templates use `{Host}`, `{Contract}`, `{ContractType}`. `requestInterfaceName` is the request's Mediator interface, such as `TimeWarp.Mediator.IAction` or `TimeWarp.Mediator.IRequest<{ContractType}.Response>`. A derived attribute in another assembly declares the templates as `const string` fields. Drift is TWM013 |
| Behaviors | `[assembly: MediatorBehavior(typeof(B<,>))]`, always woven. The host supplies `IServiceProvider` |
| Named pipelines (`ISender<TScope>`) | yes |
| Streams, pre/post processors, exception handlers | removed with the reflection runtime |
| Trimming / NativeAOT | safe, including woven behaviors |

There is one emission. `TimeWarpMediatorProfile` is removed.

## 2. Minimal host

Keep both packages on the same version. Generators does not bring `TimeWarp.Mediator` with it.

```bash
dotnet add package TimeWarp.Mediator --prerelease
dotnet add package TimeWarp.Mediator.Generators --prerelease
dotnet add package Microsoft.Extensions.DependencyInjection --prerelease
```

<!-- why: task 070 review M4, 2026-12-26 -->

With central package management, keep the versions in `Directory.Packages.props` and set the generator reference to private in the host.

```xml
<!-- host .csproj (net11.0) -->
<ItemGroup>
  <PackageReference Include="TimeWarp.Mediator" />
  <PackageReference Include="TimeWarp.Mediator.Generators" PrivateAssets="all" />
  <PackageReference Include="Microsoft.Extensions.DependencyInjection" />
</ItemGroup>
```

### Membership

A Generators reference emits a mediator by default. Set `TimeWarpMediatorGenerator=false`
to stop generated source and generator diagnostics. `TimeWarpMediatorAssembly=false`
affects analyzer membership only and does not stop emission. See
[Build properties](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/architecture.md#build-properties).
<!-- why: task 071 review M1, 2026-12-26 -->

A library that holds handlers or requests for a host can join its graph without referencing Generators:

```csharp
[assembly: MediatorAssembly]
```

That library references `TimeWarp.Mediator`. The TWM analyzer ships inside that
package.

### Request, handler, send

```csharp
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;

ServiceCollection services = new();
services.AddGeneratedMediator();
using ServiceProvider provider = services.BuildServiceProvider();
using IServiceScope scope = provider.CreateScope();

ISender sender = scope.ServiceProvider.GetRequiredService<ISender>();
string reply = await sender.Send(new Ping("hi"));

public sealed record Ping(string Message) : IRequest<string>;

public sealed class PingHandler : IRequestHandler<Ping, string>
{
  public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) =>
    ValueTask.FromResult(request.Message + " pong");
}
```

`AddGeneratedMediator()` is an `internal` extension in the generated namespace
(default `TimeWarp.Mediator.Generated`, class
`TimeWarpMediatorGeneratedServiceCollectionExtensions`). Call it from the host. The
dispatcher is transient. Handlers, behaviors, behavior chains, and `HandlerCache` are
scoped. A singleton dispatcher was not faster than a reused transient instance on the
.NET 10 send benchmark, so the method does not take a `ServiceLifetime`
(why: task 020 measurement 2026-10-28). Resolve `ISender` from a scope.

`ICommand`, `ICommand<T>`, `IQuery<T>`, `IAction`, and `IIdempotentCommand` /
`IIdempotentCommand<T>` are markers. Handlers implement `IRequestHandler`. Kind is on
`MediatorManifest`.

### Notifications

```csharp
IPublisher publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
await publisher.Publish(new OrderPlaced(42));

public sealed record OrderPlaced(int OrderId) : INotification;

public sealed class EmailOnOrderPlaced : INotificationHandler<OrderPlaced>
{
  public ValueTask Handle(OrderPlaced notification, CancellationToken cancellationToken) =>
    ValueTask.CompletedTask;
}
```

`Publish` awaits handlers sequentially in display-name order, most-derived notification type
first, including handlers of base types and `INotification`.

### Pipeline behaviors

```csharp
[assembly: MediatorBehavior(typeof(LoggingBehavior<,>))]

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
  where TRequest : notnull
{
  public async ValueTask<TResponse> Handle(
      TRequest request,
      MessageHandlerDelegate<TRequest, TResponse> next,
      CancellationToken cancellationToken)
  {
    TResponse response = await next(request, cancellationToken);
    return response;
  }
}
```

Constraints select the requests a behavior wraps (`where TRequest : ICommand`,
`where TRequest : IIdempotent`). A constraint that matches nothing is TWM011.

### Named pipelines

Pipelines are empty marker types.

```csharp
[assembly: MediatorBehavior(typeof(ClientStampBehavior<,>), Scope = typeof(ClientPipeline))]

services.AddGeneratedMediator();
services.AddGeneratedMediator<ClientPipeline>();

ISender<ClientPipeline> client = scope.ServiceProvider.GetRequiredService<ISender<ClientPipeline>>();
string reply = await client.Send(new ClientPing());

public sealed class ClientPipeline
{
}

[MediatorScope(typeof(ClientPipeline))]
public sealed class ClientPing : IRequest<string>
{
}
```

- `[MediatorScope]` goes on a type, a containing type, or the assembly.
- A behavior without `Scope` runs on the unscoped pipeline only.
- `AddGeneratedMediator()` does not dispatch scoped requests.
- Re-entrant sends stay in a pipeline when the handler injects `ISender<TScope>`.

Details: [m2-named-pipelines.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/m2-named-pipelines.md).

### Manifest

The internal `MediatorManifest.Json` document (version 2) lists each request's kind, response,
scope and ordered behaviors. It has no profile field. Nuru reads the MSBuild properties `TimeWarpMediatorGenerator` and `TimeWarpMediatorNamespace` to detect the generated mediator and locate its namespace.

<!-- why: task 074, 2026-12-26 -->

## 3. Diagnostics

See the rule descriptions and fixes in
[diagnostics.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/diagnostics.md).

## 4. Gotchas

- **Generated types are `internal`.** `Mediator`, `Sender_*`, `Publisher_*`,
  `MediatorManifest`, and the `AddGeneratedMediator` class are internal to the compilation
  that emits them. Other assemblies take `ISender` / `IPublisher` / `IMediator` from DI.
- **Friend of two hosts.** `InternalsVisibleTo` re-exposes those types, so one test project
  that is a friend of two hosts sees two `Mediator` types (CS0436 / CS0121). Alias one
  reference and use `extern alias`, or give each host its own `TimeWarpMediatorNamespace`.
- **Leave the generator reference on the host.** A library such as Nuru references `TimeWarp.Mediator`, opts in with
  `[assembly: MediatorAssembly]`, and leaves the generator reference on the app. The app
  calls `AddGeneratedMediator()`.
- **`TimeWarpMediatorNamespace`.** Default `TimeWarp.Mediator.Generated`. Set it when two
  hosts' generated types meet in one compilation.
- **SDK compiler.** The packages, the generator, and the analyzer target net11.0 only (since 15.0.0-beta.9). Build with the .NET 11 SDK (11.0.100 or later) and `dotnet build`. Visual Studio and .NET Framework MSBuild are not supported. The SDK compiler must be at least the Roslyn version the packages reference; an older SDK reports CS8032/CS9057 and the generator emits nothing. `net10.0` hosts stay on 15.0.0-beta.8 or earlier.
- **`using static TimeWarp.Mediator.Unit`.** Signatures are unaffected. A bare `ValueTask`
  in an expression is ambiguous (CS0229). Write `Unit.ValueTask` for the value and
  `System.Threading.Tasks.ValueTask` for the type's statics. The removed `Unit.Task`
  property did not hide `Task`.
- **Synchronous `Send` failures are thrown.** A null request, `NoHandlerException`, and a
  handler that throws before returning a `ValueTask` escape `Send`. A faulted `ValueTask`
  stays faulted until awaited. `Enumerable.Select` into `Task.WhenAll` does not capture the
  synchronous throw.
- **Membership is opt-in for libraries.** Without `[assembly: MediatorAssembly]`, a library's
  handlers are left out. A concrete typed `Send` of that library's request in a generator
  host reports TWM014 when no dispatcher handles it. A call through `Send(object)` can
  still throw `NoHandlerException`. TWM001 fires when the
  request type is in a member assembly and no handler binds it.
- **`Send(object)`** of a request from another pipeline compiles and throws
  `NoHandlerException` at runtime.

## 5. Migrating

[migration.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/migration.md)
covers package IDs, `ValueTask` signatures, `Unit.ValueTask`, and removed types.
Breaking changes with finding numbers:
[15.0.0.md](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/release-notes/15.0.0.md).
