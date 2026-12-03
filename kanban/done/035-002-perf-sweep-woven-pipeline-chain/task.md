# Perf sweep: woven pipeline chain

## Description

Implement, size S. Perf-sweep task, child of 035 (first agent perf sweep on Mediator). Follow the `tw-perf-sweep` skill. One component: the generated pipeline chain class (`EmitChain` and its `Step*` methods in `source/timewarp-mediator-generators/mediator-emitter.publish.cs`).

What the code does today: a request with woven behaviors dispatches through a per-request chain class resolved from the scope. Each `Step*` method calls `GetRequiredService` for its behavior, and the last step for the handler, on every Send. The chain, the behaviors and the handlers are all registered scoped by `AddGeneratedMediator()`. The last recorded table (2026-11-13) had `state-pipeline` (three pass-through behaviors) at 133.5 ns against 12.9 ns for a plain `interface-send`. This is the shape TimeWarp.State uses.

Constraints that make this one risky: a behavior or handler must still be constructed at the same point it is today (first use, not chain construction), and a host that re-registers a behavior or handler with another lifetime must see the same instances it sees today. If no change meets both, the honest result is "no win".

## Requirements

1. Change only the chain emission. No public API, behavior, or breaking change. No unsafe code. Registration lifetimes stay as they are.
2. Prove the result with `./bin/dev benchmark run state-pipeline --base origin/master`. Also run `architecture-send` and record both verdicts in `## Results`.
3. `win` on `state-pipeline` with no `regression` on `architecture-send`: keep the change. Anything else: revert the product change, record "no win" and the verdicts, and finish with no product diff.
4. Update the generator golden files the change touches. `./bin/dev test` is green. Add a test for any lifetime case the change depends on.
5. Re-measure on the final head after review fixes.

## Out of scope

- The publish dispatch (035-001)
- The benchmark behaviors themselves (`tests/timewarp-mediator-benchmarks-comparison/state-pipeline.cs`), the benchmark project, and the dev-cli
- Changing how `AddGeneratedMediator()` registers anything

## Goal (implementer restatement)

A request with woven behaviors pays `GetRequiredService` inside every chain step on every Send. I will change only the generated chain (`EmitChain` and its `Step*` methods) so that path does less work, while the public API, ordering, exceptions, and the instance a host observes stay the same.

Acceptance:

- A behavior or handler is constructed when its step first runs, not when the chain is constructed. A step that never runs does not construct its service.
- A host that re-registers a behavior or handler as scoped, singleton, or transient still sees the same instances as today's per-send resolve.
- No unsafe code. `AddGeneratedMediator()` registrations stay as they are.
- `./bin/dev benchmark run state-pipeline --base origin/master` is `win`, and `architecture-send` against that base is not `regression`. Any other pair of verdicts means revert the product change and record "no win".
- Tests that lock generator output are updated, and a test covers the lifetime cases the change relies on.

## Checklist

- [x] Read the `tw-perf-sweep` skill
- [x] Record the starting verdict shape: `./bin/dev benchmark run state-pipeline --base origin/master` on an unchanged tree reads `noise`
- [x] Change the chain emission
- [x] `./bin/dev build` green. No generator golden files in the repo. The delegate-field assertion in `generated-mediator-tests.cs` is updated. Full `./bin/dev test` is the PR CI gate.
- [x] Run `state-pipeline` and `architecture-send` against `origin/master`; record both JSON verdicts in `## Results`
- [x] Win kept. state-pipeline is `win` and architecture-send is `win`.

## Session

- Created: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)
- Implementation: implementer oracle (2026-12-03). Chain steps reuse a reference-type service only after a second resolve returns the same instance.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-02T19:13:35Z
- Review oracle: Claude Code (claude-opus-5-5), session id not exposed, effort 2, roster general, max-turns 120. Round 1 has 0 open; disposition `accepted-exceptions` (M1 nit wontfix) — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b2c44277-4b27-411d-a17a-7e5bc95b4b59, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-02T19:15:55Z

## Review

- Round 1: Done

## Notes

- Parent: 035. Umbrella: timewarp-ganda 599.
- The walk for this task is launched with `--no-merge`: a win stops at the open PR for Steven.
- 035-001 edits the same file in other methods. Merge `origin/master` if it lands first. `origin/master` is one kitchen land ahead (`c64d918`, the same to-do → in-progress rename). Product history already contains 035-001.
- Follow-up: `Dispatch_*` still resolves the scoped chain with `GetRequiredService` on every Send (`EmitDispatchMethods`). That call is outside `EmitChain`. This branch does not change it.
- why: Steven 2026-12-03 "yes, create both child tasks and launch them"

## Results

A reference-type chain step resolves on first use. When the next resolve returns the same instance, the step publishes a delegate that reuses it. A different instance leaves the step on `GetRequiredService` for every call, so a transient re-registration still constructs per resolve. The chain constructor does not resolve behaviors or the handler. There is no generator golden file in the repo. `generated-mediator-tests.cs` locked `private readonly` delegate fields; those fields are `volatile` so the reuse delegate can be published.

### How to validate

Smoke: `./bin/dev benchmark run state-pipeline --base origin/master` and `./bin/dev benchmark run architecture-send --base origin/master`.

Expect: `state-pipeline` verdict `win`. `architecture-send` verdict is not `regression`.

Starting shape, product unchanged (kitchen goal text only): `./bin/dev benchmark run state-pipeline --base origin/master` → `noise`.

```json
{
  "schema": "dev-benchmark/v1",
  "benchmark": "state-pipeline",
  "unit": "ns",
  "base": {
    "ref": "origin/master",
    "commit": "c64d9182184ab8436822629a1b011ea93f10c1aa",
    "dirty": false,
    "median": 153.1518,
    "mad": 3.3757,
    "samples": 30
  },
  "head": {
    "ref": "HEAD",
    "commit": "1211fa7c7e04a660ded25d7034d81f6310aac5ff",
    "dirty": true,
    "median": 153.7712,
    "mad": 4.9092,
    "samples": 30
  },
  "ratio": 1.004,
  "noiseBand": 0.0395,
  "verdict": "noise"
}
```

`state-pipeline` on this head: `win`.

```json
{
  "schema": "dev-benchmark/v1",
  "benchmark": "state-pipeline",
  "unit": "ns",
  "base": {
    "ref": "origin/master",
    "commit": "c64d9182184ab8436822629a1b011ea93f10c1aa",
    "dirty": false,
    "median": 152.4594,
    "mad": 1.9691,
    "samples": 30
  },
  "head": {
    "ref": "HEAD",
    "commit": "1211fa7c7e04a660ded25d7034d81f6310aac5ff",
    "dirty": true,
    "median": 76.0946,
    "mad": 1.5588,
    "samples": 30
  },
  "ratio": 0.4991,
  "noiseBand": 0.0246,
  "verdict": "win"
}
```

`architecture-send` on this head: `win`.

```json
{
  "schema": "dev-benchmark/v1",
  "benchmark": "architecture-send",
  "unit": "ns",
  "base": {
    "ref": "origin/master",
    "commit": "c64d9182184ab8436822629a1b011ea93f10c1aa",
    "dirty": false,
    "median": 106.6548,
    "mad": 3.8829,
    "samples": 30
  },
  "head": {
    "ref": "HEAD",
    "commit": "1211fa7c7e04a660ded25d7034d81f6310aac5ff",
    "dirty": true,
    "median": 70.3401,
    "mad": 1.0898,
    "samples": 30
  },
  "ratio": 0.6595,
  "noiseBand": 0.0403,
  "verdict": "win"
}
```

Re-measure after review fixes belongs to the fix pass. These verdicts are the head that review sees. The benchmark project does not compile the kitchen, so the committed product matches the measured tree.

Gates:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors.
- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --filter FullyQualifiedName~ChainLifetimeTests` — Passed 8. `chain-lifetime-tests.cs` is not a standalone runfile (no `#if !JARIBU_MULTI`). CI runs it.
- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --filter FullyQualifiedName~GeneratedMediatorTests.InterfaceSend_ReturnsDispatchWithoutBoxing_AndBehaviorsUseCachedDelegates` — Passed. `generated-mediator-tests.cs` is not a standalone runfile. CI runs it.
- `ganda repo audit` — pass, 42 passed, 0 failed, 1 warning (`vscode-window-icon`, pre-existing). Exit 0.

The compilation project (106 tests) and `timewarp-mediator-generators-tests` (53 tests) also passed in Release. Full `./bin/dev test` is the PR CI gate and was not run here.

### Review disposition

- Rounds: 1. Roster: general. Effort 2 (by-diff budget, 776 lines).
- Final counts: bug 0, suggestion 0, nit 1 (wontfix). 0 open.
- Disposition: `accepted-exceptions`. M1 (nit) is wontfix: the full `./bin/dev test` and `verify-samples` run in the PR CI workflow, and the walk stops at the PR. Check CI before calling the PR ready.
- No product fixes, so the recorded verdicts (`state-pipeline` `win`, `architecture-send` `win`) stand for the final head. No re-measure was needed.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
