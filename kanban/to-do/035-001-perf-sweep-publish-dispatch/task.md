# Perf sweep: publish dispatch

## Description

Implement, size S. Perf-sweep task, child of 035 (first agent perf sweep on Mediator). Follow the `tw-perf-sweep` skill. One component: the generated publish dispatch, emitted by `source/timewarp-mediator-generators/mediator-emitter.publish.cs` (`EmitPublishCore` and the `Publish<TNotification>` entry).

What the code does today: when a host has more than one notification type, `Publish<TNotification>` calls a private `async ValueTask PublishTyped<TNotification>` that tests each bound type in turn and awaits each match. That runs an async state machine on every publish, including when the one matching handler completes synchronously. The last recorded table (2026-11-13) had `interface-publish` at 21.6 ns against 12.9 ns for `interface-send`.

The sequential multi-match exists for notification inheritance: a derived notification also reaches handlers bound to its base types, most-derived first. Keep that behavior exactly. A fast path is only valid where it cannot change which handlers run, their order, or how exceptions surface.

## Requirements

1. Change only the publish dispatch emission. No public API, behavior, or breaking change. No unsafe code.
2. Prove the result with `./bin/dev benchmark run interface-publish --base origin/master`. Also run `scoped-publish` and record both verdicts in `## Results`.
3. `win` on `interface-publish` with no `regression` on `scoped-publish`: keep the change. Anything else: revert the product change, record "no win" and the verdicts, and finish with no product diff.
4. Update the generator golden files the change touches. `./bin/dev test` is green.
5. Re-measure on the final head after review fixes.

## Out of scope

- The woven pipeline chain (035-002)
- `Publish(object)` unless the same edit covers it at no extra risk
- Benchmark project or dev-cli changes

## Checklist

- [ ] Read the `tw-perf-sweep` skill
- [ ] Record the starting verdict shape: `./bin/dev benchmark run interface-publish --base origin/master` on an unchanged tree reads `noise`
- [ ] Change the publish dispatch emission
- [ ] `./bin/dev build` and `./bin/dev test` green, golden files updated
- [ ] Run `interface-publish` and `scoped-publish` against `origin/master`; record both JSON verdicts in `## Results`
- [ ] No win: revert the product change and record "no win"

## Session

- Created: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)

## Notes

- Parent: 035. Umbrella: timewarp-ganda 599.
- The walk for this task is launched with `--no-merge`: a win stops at the open PR for Steven.
- If a second hot spot shows up, write it here as a follow-up. Do not fix it on this branch.
- why: Steven 2026-12-03 "yes, create both child tasks and launch them"
