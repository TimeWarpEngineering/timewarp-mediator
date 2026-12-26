# Samples

The three executables target `net11.0`. The sibling generator targets `netstandard2.0`.
`./bin/dev verify-samples` builds all projects, then publishes and runs each executable
as a native binary. CI uses `--no-build` to skip the initial build. Each executable treats
warnings as errors and exits with a nonzero code if its results are wrong.

Reference `TimeWarp.Mediator` and `TimeWarp.Mediator.Generators`. Registration is
`AddGeneratedMediator()` from the generated namespace. The host supplies `IServiceProvider`.
Behaviors are woven.

| Sample | Shows | Output |
|--------|-------|-----------------|
| `timewarp-mediator-examples-aot` | NativeAOT publish with trim and AOT analyzers as errors, `AddGeneratedMediator()`, a behavior that runs on both sends, and notification dispatch | `aot-pong` |
| `timewarp-mediator-examples-named-pipelines` | `ISender<TScope>` named pipelines with disjoint handlers and behaviors | `client:hello`, `server:hello` |
| `timewarp-mediator-examples-generated-requests` | A sibling generator (`timewarp-mediator-examples-generated-requests-generator`) emits an Action and Handler per contract. `[ContractActions]` derives from `GeneratedRequestPatternAttribute`, so `Send` dispatches them and the woven behavior runs | `greet:Hello, Ada`, `add:5` |

## Packed-nupkg consumer

The samples use `ProjectReference`. The consumer that restores the real nupkgs is
`tests/timewarp-mediator-package-smoke`, which `./bin/dev pack` builds and runs against
`artifacts/packages`.
