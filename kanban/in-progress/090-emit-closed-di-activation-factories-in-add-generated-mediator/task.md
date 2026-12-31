# Emit closed DI activation factories in AddGeneratedMediator

## Description

`source/timewarp-mediator-generators/mediator-emitter.registration.cs` currently registers generated dispatchers, chains, `HandlerCache`, handlers, and closed pipeline behaviors using reflection-based DI overloads (`AddTransient<T>(services)` and `AddScoped<T>(services)`).

When resolving services under reflection-free AOT runtimes such as `net11.0-netwasm` (`NetWasm.Sdk` 0.18.1), stock `Microsoft.Extensions.DependencyInjection` throws `PlatformNotSupportedException` on member lookup while trying to reflectively locate constructors for `Sender_*`, `Publisher_*`, `Mediator`, `HandlerCache`, `Chain_*`, handlers, and closed behaviors.

Because the source generator already knows the exact constructors of its own generated types and has Roslyn symbols for every concrete handler and closed behavior in the graph, emitting closed factory delegates (`static sp => new T(...)`) removes reflection activation completely while preserving existing lifetimes, DI semantics, and NativeAOT / Blazor / desktop compatibility.

## Requirements

- Keep the public and generated extension signatures (`AddGeneratedMediator()`, `AddGeneratedMediator<TScope>()`) and service lifetimes (`Transient` for `Mediator` / `Sender_*` / `Publisher_*` and their interfaces; `Scoped` for handlers, closed behaviors, `Chain_*`, and `HandlerCache`) unchanged.
- Emit closed factory delegates (`static sp => new ...`) for all generated types:
  - `Mediator`, `Sender_*`, `Publisher_*` (taking `sp`)
  - `HandlerCache` (taking `sp`)
  - `Chain_*` (taking `sp`)
- Emit closed factory delegates (`static sp => new T(...)`) for every registered request handler, notification handler, and closed pipeline behavior:
  - Select the constructor following standard `Microsoft.Extensions.DependencyInjection` rules (`[ActivatorUtilitiesConstructor]` if present, otherwise the single public constructor or the public constructor resolvable under DI rules; handle parameterless constructors cleanly).
  - Resolve each constructor parameter from `sp`:
    - Required parameter (non-nullable / no default value): `ServiceProviderServiceExtensions.GetRequiredService<TParam>(sp)`.
    - Optional / default-value parameter: `sp.GetService(typeof(TParam))` falling back to the declared default value (or `default` for nullable reference/value types with default).
    - Keyed services (`[FromKeyedServices(...)]`): resolve via `IKeyedServiceProvider` / `GetRequiredKeyedService` / `GetKeyedService` if present.
    - If a handler or behavior has an ambiguous / non-accessible / unsupported constructor shape that cannot be emitted as a closed factory, emit a clear diagnostic or fall back safely while documenting the exact boundary.
- Verify no reflection constructor lookup is triggered when resolving `IMediator`, `ISender`, `IPublisher`, `ISender<TScope>`, `IPublisher<TScope>`, handlers, or closed behaviors from stock `Microsoft.Extensions.DependencyInjection`.
- Keep all existing tests, multi-assembly scope tests, and NativeAOT samples passing (`./bin/dev build`, `./bin/dev test`).

## Checklist

- [x] Emit closed factory delegates (`static sp => new ...`) for `Mediator`, `Sender_*`, `Publisher_*`, `HandlerCache`, and `Chain_*` in `mediator-emitter.registration.cs`
- [x] Emit closed factory delegates for concrete request handlers, notification handlers, and closed pipeline behaviors (supporting required, optional/default, `[ActivatorUtilitiesConstructor]`, and `[FromKeyedServices]` parameters)
- [x] Preserve exact service lifetimes and cross-assembly scoped `Send`/`Publish` behavior
- [x] Add generator and runtime tests covering parameterless, multi-dependency, optional/default, `[ActivatorUtilitiesConstructor]`, keyed, generic closed-behavior, and scoped multi-assembly handlers
- [ ] Verify `./bin/dev build` and `./bin/dev test` (including NativeAOT samples) pass cleanly

## Session

- Created: 2313155 (2026-12-31)

## Notes

- Motivated by `timewarp-state` tasks 188 and 234 (NetWasm.UI integration on `net11.0-netwasm`).
- `net11.0-netwasm` restores `TimeWarp.Mediator` `15.0.0-beta.13` directly via NuGet roll-forward, so no `net10.0` target framework is needed.
- Unblocks removing hand-wired DI factories in `timewarp-state` task 236 (`timewarp-state-netwasm`).
