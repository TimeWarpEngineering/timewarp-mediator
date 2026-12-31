# TimeWarp.Mediator.Generators

Source generator for TimeWarp Mediator 15.0. It emits one internal mediator. `Send` returns the handler `ValueTask`. The host supplies `IServiceProvider`, and registered pipeline behaviors are woven. The path is trim and NativeAOT safe.

## Install

```bash
dotnet add package TimeWarp.Mediator --prerelease
dotnet add package TimeWarp.Mediator.Generators --prerelease
```

Reference both packages at the same version. The generator checks that a declared handler name is a constant and a valid type name. For attributes from another assembly it reads the constructor parameter `handlerTypeName`. After generation the [TWM analyzer](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/diagnostics.md) checks that the declared handlers and requests exist and match their contracts.

## Example

```csharp
using Microsoft.Extensions.DependencyInjection;
using TimeWarp.Mediator;
using TimeWarp.Mediator.Generated;

ServiceCollection services = new();
services.AddGeneratedMediator();
using ServiceProvider provider = services.BuildServiceProvider();
using IServiceScope scope = provider.CreateScope();
string reply = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new Ping());

public sealed class Ping : IRequest<string> { }

public sealed class PingHandler : IRequestHandler<Ping, string>
{
  public ValueTask<string> Handle(Ping request, CancellationToken cancellationToken) =>
    ValueTask.FromResult("Pong");
}
```

The host that references this package is a graph member. A library opts in with `[assembly: MediatorAssembly]` and does not reference this package. Register a pipeline behavior with `[assembly: MediatorBehavior(typeof(MyBehavior<,>))]`. `AddGeneratedMediator()` lives in the generated namespace (`TimeWarp.Mediator.Generated` unless `TimeWarpMediatorNamespace` is set).

## Migration

15.0 is a breaking release.

- Handlers and `ISender` / `IPublisher` return `ValueTask`. Behaviors take `MessageHandlerDelegate<TRequest, TResponse>` and call `next(request, cancellationToken)`.
- `TimeWarp.Mediator` and this generator target net11.0 only (since 15.0.0-beta.9). `net10.0` consumers stay on 15.0.0-beta.8 or earlier. Build with the .NET 11 SDK (11.0.100 or later) and `dotnet build`. Visual Studio and .NET Framework MSBuild are not supported. The SDK compiler must be at least the Roslyn version the packages reference; an older SDK reports CS8032/CS9057 and the generator emits nothing.
- A missing or duplicate handler is a build error.
- `TimeWarpMediatorProfile` is removed. Nuru reads the MSBuild properties `TimeWarpMediatorGenerator` and `TimeWarpMediatorNamespace` to detect the generated mediator and locate its namespace.

Steps: [Migration to 15.0](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/migration.md).

## Documentation

- [Repository readme](https://github.com/TimeWarpEngineering/timewarp-mediator#readme)
- [Architecture](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/architecture.md)
- [Diagnostics](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/diagnostics.md)
- [15.0.0 release notes](https://github.com/TimeWarpEngineering/timewarp-mediator/blob/master/documentation/release-notes/15.0.0.md)

## License

Released under The Unlicense. The `notice` and `unlicense` files ship in this package.

## Constructor activation

Generated dispatchers, chains and caches receive the current service provider directly.
For handlers and behaviors the generator calls the public constructor marked with
`[ActivatorUtilitiesConstructor]` or selects the longest resolvable public constructor.
It checks service availability before constructing dependencies. Conflicting resolvable
overloads throw on resolution. Nullable and optional parameters use their default when
absent, and explicit `[FromKeyedServices(key)]` keys use keyed resolution.

For factory registrations, `ServiceDescriptor.ImplementationType` is null. Check
`ServiceType` and `ImplementationFactory` when inspecting registrations.
`ValidateOnBuild` cannot inspect the factory's dependencies. A missing required service
fails when the handler or behavior is first resolved. To catch this in a test, create
a scope and resolve each concrete handler and closed behavior with `GetRequiredService`.

The generator retains stock DI type registration when another generator supplies a
handler whose symbol is unavailable, no public constructor exists, multiple constructors
are marked, or a candidate requires inaccessible, extern-alias-only, unresolved, by-reference, pointer or
ref-like parameters, inherited service keys, or required members without
`[SetsRequiredMembers]`. These cases still need runtime constructor metadata.
For a reflection-free host, expose a supported constructor or override that registration
with a factory after calling `AddGeneratedMediator`.
