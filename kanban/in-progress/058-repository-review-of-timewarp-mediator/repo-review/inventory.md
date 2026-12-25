# Inventory

Facts read in the source checkout (branch `master`, clean `git status`). Its `HEAD` is `9c418d69`.
`git diff --stat` from the reviewed revision `202c76e8` to that `HEAD` shows only the host's own
`task.md`, which the identity excludes. So the files read here are the reviewed snapshot.

This file records facts, not findings. Findings start in the boundary phase.

## Projects and packages

`timewarp-mediator.slnx` lists 12 projects. The package smoke project and the dev CLI are outside it.

| Project | Target | Output | Owns |
|---------|--------|--------|------|
| `source/timewarp-mediator` | `net11.0` | package `TimeWarp.Mediator` (contracts DLL plus the analyzer DLL) | message, handler, behavior, and sender contracts; membership attributes; `Unit`; `NoHandlerException` |
| `source/timewarp-mediator-generators` | `net11.0` | package `TimeWarp.Mediator.Generators` (generator DLL plus `buildTransitive` props) | message graph for the host, emitted dispatcher, manifest, DI registration |
| `source/timewarp-mediator-analyzers` | `net11.0` | not packable; its DLL ships inside `TimeWarp.Mediator` | symbol-walk graph, `RequestHandlerAnalyzer`, all TWM descriptors, sources shared with the generator |
| `samples/timewarp-mediator-examples-aot` | `net11.0` | Exe, `PublishAot` | woven behavior under trim and AOT warnings as errors |
| `samples/timewarp-mediator-examples-named-pipelines` | `net11.0` | Exe | scoped senders and publishers |
| `samples/timewarp-mediator-examples-generated-requests` | `net11.0` | Exe | host whose requests come from another generator |
| `samples/timewarp-mediator-examples-generated-requests-generator` | `netstandard2.0` | analyzer reference | the stand-in sibling generator |
| `tests/timewarp-mediator-generators-tests` | `net11.0` | xunit | runs the generator at build time and dispatches through its output |
| `tests/timewarp-mediator-generators-compilation-tests` | `net11.0` | xunit | compiles in-memory hosts with the generator and the analyzer |
| `tests/timewarp-mediator-analyzers-tests` | `net11.0` | xunit | analyzer alone |
| `tests/timewarp-mediator-benchmarks-comparison` | `net11.0` | Exe | TimeWarp, MediatR, and martinothamar rows; `--metric` for `dev benchmark` |
| `tests/timewarp-mediator-benchmarks-martinothamar-scoped` | `net11.0` | library | scoped martinothamar peer |
| `tests/timewarp-mediator-package-smoke` (not in slnx) | `net11.0` | Exe | outside consumer of the two packed nupkgs |
| `tools/dev-cli/dev.cs` (runfile, not in slnx) | `net11.0` | AOT binary `bin/dev` | build, test, verify-samples, pack, workflow |

- One product version: `15.0.0-beta.14`, `source/Directory.Build.props:7`.
- Central package management: `Directory.Packages.props:5`. Roslyn pin 5.12.0 (`:38`), DI 11.0.1 (`:39`),
  `TimeWarp.Nuru` 4.0.0-beta.28 (`:26`).
- Runfile directives: one, `#:property TargetFramework=net11.0` (`tools/dev-cli/dev.cs:2`). There are no
  `#:project` or `#:package` lines; the dev CLI's packages come from `tools/dev-cli/Directory.Build.props:31-35`.
- No `package.json`, `go.mod`, or other non-.NET manifest.
- `nuget.config` maps every package to nuget.org. The smoke project has its own `nuget.config` that maps
  `TimeWarp.Mediator` and `TimeWarp.Mediator.*` to `artifacts/packages`.

## Ownership of the message graph

Two implementations apply the graph rules, over different inputs:

| | Symbol walk | Fact path |
|---|---|---|
| Entry | `MessageGraphBuilder.Build` (`message-graph-builder.cs:80`) | `CandidateGraph.Create` (`candidate-graph.cs:28`) |
| Input | `Compilation` symbols | equatable `HostInput`, `ReferencedInput`, `MembershipOptions` |
| Output | `MessageGraph` (`message-graph.cs:7`) | `EmissionGraph` (`emission-graph.cs:12`), rendered to a `MediatorModel` |
| Called by | `RequestHandlerAnalyzer` only (`request-handler-analyzer.cs:60`) | `MediatorGenerator` (`mediator-generator.cs:81`) |
| Reports | TWM001 to TWM003 in a library; TWM012; the graph behind TWM004 | TWM001 to TWM003, TWM007, TWM008, TWM010, TWM011 in a host; unreadable-name TWM012; unreadable-pattern TWM013 |

- `candidate-graph.cs:6` and `:11-13` (Design) state the intent: the same decisions as
  `MessageGraphBuilder`, kept apart so the model step takes no `Compilation`. Task 021-006 made the split.
- The generator project compiles 11 analyzer source files into itself
  (`timewarp-mediator-generators.csproj:34-44`), including the three `message-graph-builder` files.
  A search of the generator's own files finds one `MessageGraphBuilder` member called there,
  `ResolveScope` (`candidate-extractor.cs:209`, `:282`); the shared `request-pattern.type-names.cs:98`
  and `:109` call the same member.
- `review-findings-tests.cs:2` says it covers output parity with the symbol walk. No test names
  `MessageGraph` or calls `MessageGraphBuilder.Build`, so parity is checked by scenario, not by
  comparing the two graphs.

## Public API surface

`TimeWarp.Mediator` (namespace `TimeWarp.Mediator`):

- Messages: `IRequest`, `IRequest<out TResponse>`, `ICommand`, `ICommand<out TResponse>`,
  `IQuery<out TResponse>`, `IIdempotent`, `IIdempotentCommand`, `IIdempotentCommand<out TResponse>`,
  `IAction`, `INotification`
- Handlers and pipeline: `IRequestHandler<in TRequest>`, `IRequestHandler<in TRequest, TResponse>`,
  `INotificationHandler<in TNotification>`, `ActionHandler<TAction>`,
  `IPipelineBehavior<TRequest, TResponse>`, `MessageHandlerDelegate<TRequest, TResponse>`
- Dispatch: `ISender`, `ISender<TScope>`, `IPublisher`, `IPublisher<TScope>`, `IMediator`
- Attributes: `MediatorAssembly`, `MediatorScope`, `MediatorBehavior`, `GeneratedMediator`,
  `GeneratedHandler` (abstract), `GeneratedRequestPattern` (unsealed, protected second constructor)
- Values: `Unit`, `NoHandlerException`
- Internal: `TypeStemIdentifierAttribute`

`TimeWarp.Mediator.Generators`: the `MediatorGenerator` type, and three MSBuild properties made
compiler-visible (`TimeWarpMediatorAssembly`, `TimeWarpMediatorGenerator`, `TimeWarpMediatorNamespace`) in
`build-transitive/timewarp-mediator-generators.props:4-14`. `MembershipOptions` also reads
`TimeWarpMediatorAssemblyName` (`membership-options.cs:51`), which that props file does not set or expose.

The analyzer assembly has public types (`MessageGraph`, `MessageGraphBuilder`, `Membership`,
`MembershipOptions`, and the binding types). It has no package of its own. The linked files compile the
same public types into the generator assembly.

Dev CLI routes in this repo: `build`, `test`, `verify-samples`, `pack`, `workflow`. `clean`, `self-install`,
`check-version`, `release`, and `benchmark` come from `TimeWarp.Nuru.DevCli` (`dev.cs:7-8` names all but `release`;
`release` is from `agent.md` and unverified here). No HTTP endpoints. No consumer templates.

## Diagnostics

Descriptors live in `diagnostic-descriptors.cs`: TWM001 to TWM004, TWM007, TWM008, TWM012, and TWM013 are errors;
TWM010 and TWM011 are warnings. TWM012 has four descriptors and TWM013 has six. TWM005, TWM006, and
TWM009 are removed (`AnalyzerReleases.Unshipped.md`).

## Generated output

Read from the emitter source. No generated file is checked in and none was on disk, and this phase runs no
build. A boundary reviewer who needs exact text must derive it from the emitters and the tests' assertions.

| Hint name | Content | Emitter |
|-----------|---------|---------|
| `Mediator.g.cs` | `[assembly: GeneratedMediator]`; `internal sealed class Mediator : IMediator` with type-switch `Send<TResponse>`, void `Send<TRequest>`, `Send(object)`, one typed `Send` per request, `Publish`, `Dispatch_*`, optional `HandlerCache` and `Chain_*` | `mediator-emitter.cs:70`, `:82-209` |
| `Sender_{Scope}.g.cs`, `Publisher_{Scope}.g.cs` | one dispatcher pair per `MediatorScope` marker | `mediator-emitter.cs:72-77` |
| `MediatorServiceCollectionExtensions.g.cs` | `AddGeneratedMediator()`; `AddGeneratedMediator<TScope>()` when scopes exist. Dispatchers are transient; handlers, behaviors, chains, and `HandlerCache` are scoped | `mediator-emitter.registration.cs:100-231` |
| `MediatorManifest.g.cs` | `Version = 2`, `Json` constant, typed request entries | `manifest-emitter.cs:20-45` |

The emitted code names `System.Runtime.CompilerServices.Unsafe` and the DI abstractions by fully qualified name.

The sample sibling generator (`action-set-generator.cs`) emits requests and handlers for its own host.

## Tests

Counts are `[Fact]` and `[Theory]` attributes found by search, not executed cases.

| Test project | Attributes | Covers |
|--------------|------------|--------|
| generators-compilation-tests | 99 | discovery, diagnostics, visibility, incrementality, chain lifetime, publish order, type switch, declared handlers and patterns, Roslyn pin |
| generators-tests | 53 | dispatch at run time: soundness, response shapes, scoped pipelines, State action sets, idempotent commands, `Unit` |
| analyzers-tests | 31 | TWM001 to TWM004 and TWM012 without the generator |
| package-smoke | one program | restore, compile, send, marker attribute, manifest from the packed nupkgs |
| samples | run by `verify-samples` | stdout is checked for the aot and named-pipelines samples only (`repo-layout.cs:59-63`) |

The dev CLI has no test project. CI runs `dev workflow` (`workflow.yml:97`). This unit ran no build or test and did not
check CI results.

## Context regions

Of 158 tracked `.cs` files under `source/`, `tools/`, `tests/`, and `samples/`, 96 have Purpose and Design, 58
have Purpose only, and 4 `global-usings.cs` files have neither.

Status: complete
