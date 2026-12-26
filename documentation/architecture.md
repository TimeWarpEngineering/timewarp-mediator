# Architecture

15.0 has one generated dispatcher and two packages. The host supplies an
`IServiceProvider`. Pipeline behaviors are woven. There is no reflection dispatcher and no
Host, Aot, or Link profile.

## Packages

| Package | Project | Target | What a reference does |
|---|---|---|---|
| `TimeWarp.Mediator` | `source/timewarp-mediator` | `net11.0` | Contracts, `Unit`, membership attributes, `GeneratedMediatorAttribute`, `GeneratedHandlerAttribute`, `GeneratedRequestPatternAttribute`, and the TWM001–TWM004, TWM012, and TWM013 analyzer DLL at `analyzers/dotnet/cs/TimeWarp.Mediator.Analyzers.dll` |
| `TimeWarp.Mediator.Generators` | `source/timewarp-mediator-generators` | `net11.0` | Source generator. Emits the dispatcher, `MediatorManifest`, and `AddGeneratedMediator`. Reports TWM007, TWM008, TWM010, and TWM011, TWM001–TWM003 in a generator host, and TWM012 when a declared handler name is not a constant |

The analyzer project `source/timewarp-mediator-analyzers` stays in the tree because the analyzer
is a compiler extension and must not become a compile reference of the contracts library. Both
target `net11.0`. It is not a NuGet package.
`TimeWarp.Mediator.Generators` does not bundle that analyzer DLL. A library that only declares
messages references `TimeWarp.Mediator` and gets TWM001–TWM004 and TWM012. A host references both packages
at the same version.

Generators and the analyzer load inside Roslyn. They target `net11.0` (since 15.0.0-beta.9), so the
compiler must run on .NET 11: build with the .NET 11 SDK (11.0.100 or later) and `dotnet build`. Visual
Studio and .NET Framework MSBuild are not supported. The SDK compiler must be at least the Roslyn version
the packages reference; an older SDK reports CS8032/CS9057 and the generator emits nothing.

## Contracts

Everything a caller awaits is a `ValueTask` or a `ValueTask<T>`.

| Kind | Types |
|---|---|
| Messages | `IRequest`, `IRequest<TResponse>`. Markers: `IAction : IRequest`, `ICommand : IRequest`, `ICommand<T> : IRequest<T>`, `IQuery<T> : IRequest<T>, IIdempotent`, `IIdempotentCommand : ICommand, IIdempotent`, `IIdempotentCommand<T> : ICommand<T>, IIdempotent`, `INotification` |
| Handlers | `IRequestHandler<TRequest, TResponse>`, `IRequestHandler<TRequest>`, `INotificationHandler<TNotification>`. Base `ActionHandler<TAction>` for a void `IAction` |
| Pipeline | `MessageHandlerDelegate<TRequest, TResponse>`, `IPipelineBehavior<TRequest, TResponse>` |
| Dispatch | `ISender`, `IPublisher`, `IMediator : ISender, IPublisher`, and `ISender<TScope>` / `IPublisher<TScope>` |
| Membership | `[assembly: MediatorAssembly]`, `[MediatorScope(typeof(TScope))]`, `[assembly: MediatorBehavior(typeof(B<,>), order)]` with optional `Scope` |
| Other generators | `GeneratedHandlerAttribute` on a request names a handler another generator emits. `GeneratedRequestPatternAttribute` on a source type declares requests and handlers another generator emits |
| Tooling | `[assembly: GeneratedMediator(typeof(Mediator))]` emitted on the host. `Unit` (`Unit.Value`, `Unit.ValueTask`). `NoHandlerException` |

Markers do not change dispatch. A command, a query, an action, and an idempotent command all
go through `IRequestHandler`. Idempotency is a declared contract: there is no idempotency key
and no dedup store. The message kind is data on `MediatorManifest` for tooling.

`IRequestHandler<TRequest, TResponse>.Handle` returns `ValueTask<TResponse>`.
`IRequestHandler<TRequest>.Handle`, `ActionHandler<TAction>.Handle`, and
`INotificationHandler<T>.Handle` return `ValueTask`. A behavior's `Handle` returns
`ValueTask<TResponse>` and calls `next(request, cancellationToken)`.

`Unit.Value` is the only `Unit` value. `Unit.ValueTask` is a cached completed
`ValueTask<Unit>`. `Unit` does not implement `IComparable`.

## Generated dispatcher

The generator emits one `internal sealed` `Mediator` per host in the generated namespace
(default `TimeWarp.Mediator.Generated`). It implements `IMediator` and takes
`IServiceProvider`. A named pipeline emits `Sender_{Scope}` and `Publisher_{Scope}` in that
same namespace. Every generated type is `internal`.

`Send<TResponse>(IRequest<TResponse>)` and `Send<TRequest>(TRequest)` where
`TRequest : IRequest` are type switches. Each arm calls a cached handler directly or uses
a private `Dispatch_*` method for a request with behaviors. Neither path boxes the response.
`Send(object)` and `Publish(object)` are the boxing paths.

A response arm reinterprets `ValueTask<TConcrete>` as `ValueTask<TResponse>` only when those
types are the same. A covariant send, or a request that implements two `IRequest<>` closures,
awaits the concrete task and casts the result. A mismatch throws `InvalidCastException`.

Typed `Send` throws `ArgumentNullException` for a null request and `NoHandlerException` for
a missing handler. Both exceptions are synchronous, even when the pipeline has behaviors.

Without behaviors, `Send` returns the handler's `ValueTask` directly. With behaviors, it
returns the first behavior's `ValueTask`. If the handler throws before returning a task,
the exception escapes the call unless a behavior captures it, as an async behavior can.
A returned faulted or canceled `ValueTask` reports the failure when awaited.

A request with behaviors resolves one scoped chain and invokes it. The chain builds its
`MessageHandlerDelegate<TRequest, TResponse>` steps once per scope and resolves each behavior
and the handler from that scope. A behavior may await before `next` and may call `next` again.
A send does not allocate a closure for the chain. Two scopes can send the same request at the
same time.

A request with no behaviors uses a scoped `HandlerCache` on the dispatcher. Each handler slot
stays empty until that request is sent, then `GetRequiredService` fills it once for the scope.
A handler that cannot be constructed fails only its own send. An unsent request does not
construct its handler. A transient registration is one instance per scope. Disposing the
scope disposes the cache, and the next send throws `ObjectDisposedException`.

That same cache holds notification handlers. A notification slot stays empty until the first
publish that needs the handler, then `GetRequiredService` fills it once for the scope. A
transient registration of a notification handler is one instance per scope on this dispatcher.
A type that handles both an unchained request and a notification has one slot, and send and
publish share it. `Publisher_{Scope}` is emitted with no request handlers, so it has no
`HandlerCache` and resolves each notification handler on every publish. A `Mediator` whose
requests all have behaviors also has no `HandlerCache` and resolves notification handlers on
every publish.

`Publish<TNotification>` stays typed and runs every assignable handler sequentially, most
derived notification type first, then each type's handlers in display-name order.

In every host, if resolving or invoking a handler throws synchronously, both `Publish`
overloads return a faulted `ValueTask` carrying the original exception. With one bound
notification, `Publish` forwards the handler's `ValueTask` directly when the call succeeds.
With several bound notifications, `Publish` observes completed handlers inline and awaits
an incomplete handler before continuing. A fault or cancellation stops dispatch and appears
on the caller's `ValueTask`. After a successful await, the remaining handlers run once in
the same order. A handler of a base notification or of
`INotification` runs for a derived notification. There is no pluggable notification publisher.

`Send(object)` orders request cases most-derived first. A runtime type with no handler of its
own dispatches through the first bound supertype in that order.

Handler discovery:

- A class that implements several handler interfaces is bound once per interface. The concrete
  type is registered once. When a class implements both `IRequestHandler<T, TResponse>` and
  `IRequestHandler<T>` for the same `T`, the two-arity binding wins.
- A concrete non-generic base that already handles an interface is not bound again on a derived
  class. Abstract and open-generic bases are not bound, so each closed derived class binds.
- Member assemblies are walked in ordinal order of assembly name. Handler lists are sorted by
  display name. That order is the notification order and the order in a TWM002 message.

The AOT sample (`samples/timewarp-mediator-examples-aot`) publishes with `PublishAot`,
`IsAotCompatible`, and trim and AOT analyzers as errors. It calls `AddGeneratedMediator()`,
resolves `IMediator` from a scope, and runs a pipeline behavior. Behaviors are woven on that
path.

## Requests another generator emits

Roslyn generators do not see each other's output. A request another generator emits into the
host gets no `Send` arm unless the host declares it. A concrete typed `Send` in the host
then reports TWM014 for an undeclared request. A call through `Send(object)` can still throw
`NoHandlerException` at runtime. A source type declares those requests with
`GeneratedRequestPatternAttribute` (`AllowMultiple`, and a consuming repo may derive its own):

```csharp
[GeneratedRequestPattern(
  "{Host}.{Contract}ActionSet.Action",
  "{Host}.{Contract}ActionSet.Handler",
  "TimeWarp.Mediator.IRequest<{ContractType}.Response>",
  typeof(CreateRole), typeof(UpdateRole))]
public partial class RoleState { }
```

The three templates are expanded once per contract. `{Host}` is the attributed type's dotted full
name, `{Contract}` the contract's simple name, and `{ContractType}` the contract's dotted full
name. Nothing else is a placeholder. The request interface is the Mediator interface the emitted
request implements, such as `TimeWarp.Mediator.IAction` (void) or
`TimeWarp.Mediator.IRequest<{ContractType}.Response>`. Its `IRequest<T>` argument is the
response. The interface is part of the declaration so that a behavior constrained
`where TRequest : IAction` still closes over the declared request.

Each expansion becomes a request binding like a discovered request whose
`GeneratedHandlerAttribute` names its handler: the same `Send` arm, the same handler cache or
`Chain_*`, and the same woven behaviors. The pipeline is the nearest existing containing type's
`[MediatorScope]` (here `RoleState`), else the assembly's. A scope attribute on the emitted request
itself is not visible. There is no runtime handler table.

A derived attribute is read the same way. Its templates are constructor parameters with the same
names (a default value is enough) or `const string` fields named `RequestTypeName`,
`HandlerTypeName`, and `RequestInterfaceName`. Its contracts are a constructor parameter named
`contracts`, which can be `params`. Const fields survive in the reference assembly a
ProjectReference passes to the compiler.

Contracts, the derived attribute, the request interface, and the response types may live in
referenced assemblies (the consumer shape is a `Web.Contracts` project and an attributes package).
Dotted names resolve by metadata name across references, and among same-named types the single
one the host can access wins, so an internal copy in another reference does not hide a contract.
Nested generic responses such as `IRequest<OneOf.OneOf<{ContractType}.Response, SharedProblemDetails>>`
resolve argument by argument. A behavior closes over a declared request only through the declared
interface and the interfaces it extends, so the declaration must name the interface the behavior
is constrained on (for example `TimeWarp.State.IAction`), not another interface the emitted request
also implements.

The analyzer checks every expansion after all generators have run (TWM013). The sample is
`samples/timewarp-mediator-examples-generated-requests`.

## Registration

`AddGeneratedMediator()` and `AddGeneratedMediator<TScope>()` are extension methods on an
`internal` class in the host's generated namespace. The default class name is
`TimeWarpMediatorGeneratedServiceCollectionExtensions`. The host file that calls them needs
`using TimeWarp.Mediator.Generated` (or the namespace set by `TimeWarpMediatorNamespace`).

`AddGeneratedMediator()` registers:

- the dispatcher as transient, also as `IMediator`, `ISender`, and `IPublisher`;
- each concrete handler type and each closed behavior type as scoped;
- a scoped chain type for each request that has behaviors;
- a scoped `HandlerCache` when any request has no behaviors.

It does not register `IRequestHandler<>`, `IPipelineBehavior<,>`, or `INotificationHandler<>`.
`AddGeneratedMediator<TScope>()` does the same for `Sender_{Scope}` / `Publisher_{Scope}` and
`ISender<TScope>` / `IPublisher<TScope>`. The cache for that scope, when it has a request with
no behaviors, is `Sender_{Scope}.HandlerCache`. `Publisher_{Scope}` has no cache. An unknown
`TScope` throws `ArgumentException`.

Resolve `ISender` from an `IServiceScope`. Handlers and the cache are scoped. The dispatcher
uses the provider it was resolved from.

### Mediator lifetime

`AddGeneratedMediator()` and `AddGeneratedMediator<TScope>()` do not take a
`ServiceLifetime`. The dispatcher is transient. Handlers, behaviors, chains, and
`HandlerCache` are scoped.

A paired .NET 10 measurement (task 020 `## Results`, BenchmarkDotNet 0.15.8,
IterationCount=8) compares a singleton dispatcher with a transient dispatcher that the
benchmark resolves once. The reused transient send is 10.320 ns (error 0.578 ns, 24 B).
The singleton send is 9.776 ns (error 0.884 ns, 24 B). The ratio is 0.95 and the ratio
standard deviation is 0.05, so the means sit inside each other's noise. `LiveCache` already
keeps the handler for the life of that instance, so a singleton registration does not
change `Send`. It is not offered. Disposing the scope disposes the cache, and the next
send on that instance throws `ObjectDisposedException`.

## MediatorManifest

The same generated namespace contains `internal static class MediatorManifest`.

- `Version` is `2`. The document has no profile field. A reader that still expects a profile
  sees version 2 instead of a silent version 1.
- `Json` is the embedded document (a source generator cannot write a loose
  `mediator.manifest.json`). It lists `requests`, `notifications`, and `membership`.
- `Requests` is an `IReadOnlyList<RequestEntry>`. `Request(string requestType)` looks up one
  entry by ordinal display name and throws `ArgumentException` when the name is missing.
- `RequestEntry` carries `Request`, `Response`, `Kind`, `Scope` (null for the unscoped
  pipeline), and `Behaviors` (closed behavior display names, pipeline order). `Requests` and
  each entry's `Behaviors` are read-only. A cast does not expose a mutable array.
- Kind constants: `KindQuery`, `KindIdempotentCommand`, `KindCommand`, `KindAction`,
  `KindRequest`. Precedence is query, then idempotent command, then command, then action,
  otherwise request. `IIdempotentCommand` also implements `ICommand` and is reported as
  `IdempotentCommand`.

Notification handlers are in the JSON `notifications` array. They are not `RequestEntry`
values.

The host assembly is marked
`[assembly: GeneratedMediator(typeof(global::….Mediator))]`. `GeneratedMediatorAttribute.MediatorType`
is the generated mediator type. Tooling reads that attribute. It does not read an MSBuild
profile.

## Membership

A project that references `TimeWarp.Mediator.Generators` emits a mediator for that
compilation. The generator includes the host and emits unless TWM008 stops it because a
runtime assembly is missing. It does not read `TimeWarpMediatorAssembly`. A library avoids
emission by not referencing Generators. It opts into a host's graph with
`[assembly: MediatorAssembly]`.

The generator package sets `TimeWarpMediatorAssembly` to `true` unless the project sets it
to `false`. The analyzer reads that property. `true`, or `[assembly: MediatorAssembly]`, puts
the compilation in the analyzer's member set. `false` does not stop the generator from
emitting.

`[MediatorScope(typeof(TScope))]` on a type, a containing type, or the assembly assigns that
pipeline. A type-level marker wins. Types with no marker join the unscoped default pipeline.
`AddGeneratedMediator()` dispatches only that default. Register
`AddGeneratedMediator<ClientPipeline>()` for the named one. Worked example:
[m2-named-pipelines.md](m2-named-pipelines.md).

`[assembly: MediatorBehavior(typeof(Behavior<,>), order)]` weaves a behavior. A lower `Order`
is outermost. Declaration order breaks ties: among equal `Order` values, the first attribute
is outermost. Omitted `Scope` means the unscoped pipeline only. A scoped pipeline does not
run unscoped behaviors.
Open generics close per request when the constraints match. A type that is not an
`IPipelineBehavior<,>` is TWM010 and is dropped. A behavior that closes over no request in its
pipeline is TWM011.

Build properties:

| Property | Read by | Meaning |
|---|---|---|
| `TimeWarpMediatorNamespace` | generator | Generated namespace. Default `TimeWarp.Mediator.Generated`. Set a distinct value on each host that shares a compilation |
| `TimeWarpMediatorAssembly` | analyzer | Analyzer membership. Default `true` on a generator reference. Does not control emission |
| `TimeWarpMediatorGenerator` | analyzer | `true` on a generator reference. The analyzer then skips TWM001–TWM003 so the generator reports them once. TWM004 stays with the analyzer. TWM012 for a missing declared handler stays with the analyzer, because only that compilation sees every generator |

`TimeWarpMediatorProfile` is removed. The host assembly name and public key come from the
compilation, so a strong-named `InternalsVisibleTo` grant still matches the host.

## Diagnostics

Ids and ownership: [diagnostics.md](diagnostics.md).

| Id | Reported by | Meaning |
|---|---|---|
| TWM001 | generator in a host, analyzer in a library | Request has no handler |
| TWM002 | generator in a host, analyzer in a library | Duplicate handler |
| TWM003 | generator in a host, analyzer in a library | Handler and message name different pipelines |
| TWM004 | analyzer | `Send` targets a request from another pipeline |
| TWM007 | generator | Member-assembly type is inaccessible |
| TWM008 | generator | `TimeWarp.Mediator` or `Microsoft.Extensions.DependencyInjection.Abstractions` is missing. Nothing is generated |
| TWM010 | generator | `[MediatorBehavior]` type is not a pipeline behavior |
| TWM011 | generator | Behavior matches no request in its pipeline |
| TWM012 | analyzer in a host when the named type is missing or is not an `IRequestHandler`; generator when the name is not a constant or not a type name; analyzer in a library for that unreadable name | `GeneratedHandlerAttribute` does not name a handler that exists after generation |
| TWM013 | generator when a `GeneratedRequestPatternAttribute` cannot be read or expanded; analyzer in a host when a declared request or handler is missing or does not match | A declaration of requests another generator emits has drifted from what that generator emits |

TWM005 and TWM006 described the removed Aot and Link profiles. TWM009 described stream,
processor, and exception-handler kinds. Those three ids are retired.

## Benchmarks

`./bin/dev benchmark list` names the TimeWarp rows of
`tests/timewarp-mediator-benchmarks-comparison`. `./bin/dev benchmark run <name> --base <git-ref>`
builds that project at the base commit and at the working tree, takes interleaved samples, and
prints one JSON object on stdout (`schema` `dev-benchmark/v1`: `ratio`, `noiseBand`, and
`verdict` of `win`, `noise`, or `regression`). The sample is nanoseconds per call. Lower is
better. Nothing reads or writes a stored baseline.

Choose a base that includes the switch to five million calls per batch (task 062).
Each side builds its own harness, so results from earlier commits are incompatible.
The host averages the first two consecutive batches where the slower one takes at
most 20% longer than the faster one. If no such pair appears within eight batches,
the sample fails and the entire run stops without a verdict.

`dotnet run` on that project with no `--metric` argument is the manual BenchmarkDotNet
comparison against MediatR and martinothamar. That ranking is not a named benchmark.

The weekly `benchmark` job runs `interface-send` against `HEAD` (the commit compared
with itself). It prints a noise-band reading. It does not fail when the verdict is
`regression`. It is not part of `./bin/dev workflow` and it does not run on a pull request.
