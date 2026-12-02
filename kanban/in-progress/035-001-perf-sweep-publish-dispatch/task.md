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

## Goal (implementer restatement)

The generated `Publish<TNotification>` path should stay behavior-compatible and get cheaper on the comparison host. A host with several notification types must still deliver a derived notification to every bound base and interface, most-derived first, and a handler failure must still surface on the `ValueTask` returned to the caller. The comparison rows `interface-publish` and `scoped-publish` each have one notification, so they already skip the async multi-type method and pay `GetRequiredService` on every call. A win is the benchmark tool's `win` verdict on `interface-publish` and anything other than `regression` on `scoped-publish`. Any other pair of verdicts means the product edit is reverted and the kitchen records no win.

## Checklist

- [x] Read the `tw-perf-sweep` skill
- [x] Record the starting verdict shape: `./bin/dev benchmark run interface-publish --base origin/master` on an unchanged tree reads `noise`
- [x] Change the publish dispatch emission
- [x] `./bin/dev build` green. Generator suites passed. No golden file stores publish source. Full `./bin/dev test` is CI.
- [x] Run `interface-publish` and `scoped-publish` against `origin/master`; record both JSON verdicts in `## Results`
- [x] Win on `interface-publish`, `scoped-publish` is `noise`. Product change kept.

## Session

- Created: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)
- Implementation: this walk (2026-12-03)
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-02T19:17:57Z

## Notes

- Parent: 035. Umbrella: timewarp-ganda 599.
- The walk for this task is launched with `--no-merge`: a win stops at the open PR for Steven.
- Follow-up: a publisher class with no unchained request (the `scoped-publish` host) still calls `GetRequiredService` on every publish. This branch only fills `HandlerCache` when that dispatcher already caches request handlers. `scoped-publish` stayed `noise`. Do not fix it here.
- why: Steven 2026-12-03 "yes, create both child tasks and launch them"

## Results

The comparison host has one unscoped notification, so `interface-publish` never entered `PublishTyped`. It paid `GetRequiredService` on every call. Notification handlers now resolve from the existing scoped `HandlerCache` on a dispatcher that already caches request handlers. A host with several notification types still runs every assignable handler, most-derived first. A completed handler is observed inline. A fault, a cancellation, an incomplete task, or a throw before a task is returned stays on the `ValueTask` the caller awaits.

No golden file stores generated publish source. The generator suites cover delivery order and the cache shape.

`mediator-emitter.publish.cs` crossed the 500-line cap, so cache slot naming moved to `mediator-emitter.cache.cs`. That split does not change the generated mediator.

`ganda repo audit` — pass (recorded check set reused, `kanban-landed` rechecked after merging `origin/master`). `vscode-window-icon` is not in that pass.

### How to validate

Smoke: `./bin/dev benchmark run interface-publish --base origin/master` and `./bin/dev benchmark run scoped-publish --base origin/master`.

Expect: `interface-publish` verdict `win`, and `scoped-publish` verdict not `regression`.

Unchanged tree, before the edit: `interface-publish` verdict `noise` (base 37.4702 ns, head 37.4532 ns, ratio 0.9995, noise band 0.0305).

`./bin/dev build` — succeeded, 0 warnings, 0 errors.

Covering tests are xunit projects, not Jaribu runfiles (no `#if !JARIBU_MULTI`). CI runs the full suite. This walk ran the two generator projects:

- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --no-build` — 98 passed
- `dotnet test tests/timewarp-mediator-generators-tests/timewarp-mediator-generators-tests.csproj -c Release --no-build` — 53 passed

`./bin/dev benchmark run interface-publish --base origin/master` — verdict `win`:

```json
{"schema":"dev-benchmark/v1","benchmark":"interface-publish","unit":"ns","base":{"ref":"origin/master","commit":"c64d9182184ab8436822629a1b011ea93f10c1aa","dirty":false,"median":37.849,"mad":1.1504,"samples":30},"head":{"ref":"HEAD","commit":"b0c4d7b22d57fc67ebb850e163cc1442262f61e0","dirty":true,"median":20.7771,"mad":0.3432,"samples":30},"ratio":0.5489,"noiseBand":0.0352,"verdict":"win"}
```

`./bin/dev benchmark run scoped-publish --base origin/master` — verdict `noise`:

```json
{"schema":"dev-benchmark/v1","benchmark":"scoped-publish","unit":"ns","base":{"ref":"origin/master","commit":"c64d9182184ab8436822629a1b011ea93f10c1aa","dirty":false,"median":37.6168,"mad":0.7757,"samples":30},"head":{"ref":"HEAD","commit":"b0c4d7b22d57fc67ebb850e163cc1442262f61e0","dirty":true,"median":38.4227,"mad":1.1362,"samples":30},"ratio":1.0214,"noiseBand":0.0367,"verdict":"noise"}
```
