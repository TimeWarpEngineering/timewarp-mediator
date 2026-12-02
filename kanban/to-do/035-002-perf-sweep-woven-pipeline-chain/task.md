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

## Checklist

- [ ] Read the `tw-perf-sweep` skill
- [ ] Record the starting verdict shape: `./bin/dev benchmark run state-pipeline --base origin/master` on an unchanged tree reads `noise`
- [ ] Change the chain emission
- [ ] `./bin/dev build` and `./bin/dev test` green, golden files updated
- [ ] Run `state-pipeline` and `architecture-send` against `origin/master`; record both JSON verdicts in `## Results`
- [ ] No win: revert the product change and record "no win"

## Session

- Created: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)

## Notes

- Parent: 035. Umbrella: timewarp-ganda 599.
- The walk for this task is launched with `--no-merge`: a win stops at the open PR for Steven.
- 035-001 edits the same file in other methods. Merge `origin/master` if it lands first.
- If a second hot spot shows up, write it here as a follow-up. Do not fix it on this branch.
- why: Steven 2026-12-03 "yes, create both child tasks and launch them"
