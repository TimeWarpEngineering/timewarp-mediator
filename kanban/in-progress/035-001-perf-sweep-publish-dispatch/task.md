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

Publish stays behavior-compatible and cheaper on the comparison host. A host with several notification types still delivers a derived notification to every bound base and interface, most-derived first. A throw before a handler returns a `ValueTask`, or a faulted, canceled, or incomplete task in the middle of that sequence, still faults the `ValueTask` the caller awaits, and later handlers stay unrun until an incomplete handler finishes. `interface-publish` and `scoped-publish` each have one notification, so they skip the multi-type method; the cost they were paying was `GetRequiredService` on every call. Keep the product edit only when the benchmark tool reports `win` on `interface-publish` and anything other than `regression` on `scoped-publish`. Any other pair means that edit comes out and the kitchen records no win.

Both publish entry points already have resume-path tests. A type that handles an unchained request and a notification has one cache slot, and send and publish both use it. The architecture note and the emitter design state that rule, that a transient notification handler is one instance per scope on that dispatcher, and that `Publisher_{Scope}` and a mediator whose requests all have behaviors resolve notification handlers on each publish.

This pass merges `origin/master` with a merge commit. That master includes the woven chain from 035-002. Both designs stay as they are: the chain still emits `EmitChainStep` and `EmitHandleReturn`, with `volatile` step fields and `Step*Cached`, and publish still fills `HandlerCache` notification slots on a dispatcher that already caches request handlers. On that merged head, `interface-publish` must read `win`, `scoped-publish` must not read `regression`, and `state-pipeline` must not read `regression`. If `interface-publish` is not `win`, the kitchen says so and 035-002's code stays.

## Checklist

- [x] Read the `tw-perf-sweep` skill
- [x] Record the starting verdict shape: `./bin/dev benchmark run interface-publish --base origin/master` on an unchanged tree reads `noise`
- [x] Change the publish dispatch emission
- [x] `./bin/dev build` green. Generator suites passed. No golden file stores publish source. Full `./bin/dev test` is CI.
- [x] Run `interface-publish` and `scoped-publish` against `origin/master`; record both JSON verdicts in `## Results`
- [x] Win on `interface-publish`, `scoped-publish` is `noise`. Product change kept.
- [x] Fix pass: resume-path tests for both publish entry points, and the cache note in the architecture doc and the emitter design
- [x] Re-measure both rows on the fix-pass head
- [x] Merge `origin/master`, keep the chain steps and the notification cache, and re-measure `interface-publish`, `scoped-publish`, and `state-pipeline`

## Session

- Created: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)
- Implementation: this walk (2026-12-03)
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-02T19:17:57Z
- Review oracle round 1: Claude Opus 5.5 (tw-implementation-review, effort 2, roster general), session id not reported, turn cap 120 — 2026-12-03. Fix pass requested for M1 and M2.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 513d9ea0-8564-49f2-ad26-03c08c6b3481, max-turns 120, artifacts general.md, merged.md — 2026-12-02T19:20:46Z
- Fix pass (implement-fix-2): resume tests, architecture note, emitter design, remeasure — 2026-12-03
- Review oracle round 2: Claude Opus 5.5 (tw-implementation-review, effort 2, roster general), session id not reported, turn cap 120 — 2026-12-03. M1 and M2 fixed, no new findings, disposition clean.
- Rework requested (Steven 2026-12-03, "merge 143 first, then rework 035-001 and merge it"): PR #143 (035-002, woven pipeline chain) merged to master and conflicts with this branch in `source/timewarp-mediator-generators/mediator-emitter.publish.cs`. Merge `origin/master` into this branch (merge commit, no rebase) and resolve the conflict so both changes stand: 035-002's chain steps (`EmitChainStep`, `EmitHandleReturn`, the `volatile` step fields and `Step*Cached`) and this task's publish dispatch and `HandlerCache` notification slots. Do not change either design. Then `./bin/dev build`, run the two generator test projects, and re-measure on the merged head: `./bin/dev benchmark run interface-publish --base origin/master` and `./bin/dev benchmark run scoped-publish --base origin/master`. Also run `state-pipeline` against `origin/master`; it must not read `regression`. Record the three verdicts in `## Results` under a "After merging master" heading. `interface-publish` not `win`: stop and say so in `## Results`; do not revert 035-002's code.
- Rework (2026-12-03): merge commit `7ef8107` keeps both designs. Chain method bodies match `origin/master` and live in `mediator-emitter.chain.cs` so the combined publish file stays under the 500-line cap. `interface-publish` is `win`. `scoped-publish` and `state-pipeline` are `noise`.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T02:25:25Z
- Review oracle round 3: Claude Opus 5.5 (tw-implementation-review, effort 3, roster general), session id not reported, turn cap 200 — 2026-12-03. Reviewed the master merge. No new findings. Disposition clean.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 943e2622-9ea5-4f87-b484-3baa65605ff2, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-03T02:27:10Z

## Review

- Round 1: M1 and M2 implemented on the fix pass.
- Round 2: Done
- Round 3: Done
## Notes

- Parent: 035. Umbrella: timewarp-ganda 599.
- The walk for this task is launched with `--no-merge`: a win stops at the open PR for Steven.
- Follow-up: a publisher class with no unchained request (the `scoped-publish` host) still calls `GetRequiredService` on every publish. This branch only fills `HandlerCache` when that dispatcher already caches request handlers. `scoped-publish` stayed `noise`. Do not fix it here.
- why: Steven 2026-12-03 "yes, create both child tasks and launch them"

## Results

The comparison host has one unscoped notification, so `interface-publish` never entered `PublishTyped`. It paid `GetRequiredService` on every call. Notification handlers now resolve from the existing scoped `HandlerCache` on a dispatcher that already caches request handlers. A host with several notification types still runs every assignable handler, most-derived first. A completed handler is observed inline. A fault, a cancellation, an incomplete task, or a throw before a task is returned stays on the `ValueTask` the caller awaits.

No golden file stores generated publish source. Compilation tests cover delivery order. `PublishResumeTests` covers the multi-type resume path for `Publish<TNotification>` and `Publish(object)`: an incomplete most-derived handler, a synchronous throw before a `ValueTask` is returned, a faulted handler, and a canceled handler. That class also checks that a type which handles an unchained request and a notification has one `HandlerCache` slot, and that send and both publish entry points reach it.

`mediator-emitter.publish.cs` crossed the 500-line cap, so cache slot naming moved to `mediator-emitter.cache.cs`. That split does not change the generated mediator.

`ganda repo audit` — pass (recorded check set reused, `kanban-landed` rechecked after merging `origin/master`). `vscode-window-icon` is not in that pass.

### Review

Round 1 (effort 2, reviewer: general) found 1 open bug and 1 open suggestion. The fix pass added `publish-resume-tests.cs` for M1. For M2 it updated `documentation/architecture.md` and the design regions in `mediator-emitter.cs` and `mediator-emitter.publish.cs`. Files: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.

Round 2 (effort 2, reviewer: general) re-checked the fix delta `46266e8..3d46692`. M1 and M2 are fixed, with no new findings. Final counts: bug 1 fixed, suggestion 1 fixed, nit 0; 0 open, 0 wontfix. Disposition: **clean**. The fix commit changes only tests, docs, and comments, so the final-head benchmark verdicts below apply to the generated code as merged. Files: `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

Round 3 (effort 3, reviewer: general) reviewed the master merge `7ef8107`. The chain emitters in `mediator-emitter.chain.cs` match `origin/master` byte for byte. The publish and cache code is unchanged from round 2. The product diff against master touches only this task's files. The three verdicts were measured on `7ef8107`, and every later commit changes only `task.md`. No new findings. Final counts: bug 1 fixed, suggestion 1 fixed, nit 0; 0 open, 0 wontfix. Disposition: **clean** (3 rounds). Files: `review/review-framework.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev benchmark run interface-publish --base origin/master` and `./bin/dev benchmark run scoped-publish --base origin/master`.

Expect: `interface-publish` verdict `win`, and `scoped-publish` verdict not `regression`.

Unchanged tree, before the edit: `interface-publish` verdict `noise` (base 37.4702 ns, head 37.4532 ns, ratio 0.9995, noise band 0.0305).

`./bin/dev build` — succeeded, 0 warnings, 0 errors.

Covering tests are xunit projects, not Jaribu runfiles (no `#if !JARIBU_MULTI`). CI runs the full suite. This walk ran the two generator projects:

- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --no-build` — 98 passed
- `dotnet test tests/timewarp-mediator-generators-tests/timewarp-mediator-generators-tests.csproj -c Release --no-build` — 53 passed

Pre-review head (not the final measurement):

`./bin/dev benchmark run interface-publish --base origin/master` — verdict `win`:

```json
{"schema":"dev-benchmark/v1","benchmark":"interface-publish","unit":"ns","base":{"ref":"origin/master","commit":"c64d9182184ab8436822629a1b011ea93f10c1aa","dirty":false,"median":37.849,"mad":1.1504,"samples":30},"head":{"ref":"HEAD","commit":"b0c4d7b22d57fc67ebb850e163cc1442262f61e0","dirty":true,"median":20.7771,"mad":0.3432,"samples":30},"ratio":0.5489,"noiseBand":0.0352,"verdict":"win"}
```

`./bin/dev benchmark run scoped-publish --base origin/master` — verdict `noise`:

```json
{"schema":"dev-benchmark/v1","benchmark":"scoped-publish","unit":"ns","base":{"ref":"origin/master","commit":"c64d9182184ab8436822629a1b011ea93f10c1aa","dirty":false,"median":37.6168,"mad":0.7757,"samples":30},"head":{"ref":"HEAD","commit":"b0c4d7b22d57fc67ebb850e163cc1442262f61e0","dirty":true,"median":38.4227,"mad":1.1362,"samples":30},"ratio":1.0214,"noiseBand":0.0367,"verdict":"noise"}
```

Fix pass, final head. `./bin/dev build` — succeeded, 0 warnings, 0 errors.

`ganda repo audit` — pass (42 passed, 0 failed, 1 warning). `vscode-window-icon` is the warning.

`publish-resume-tests.cs` is an xunit class, not a Jaribu runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` takes no file argument, so this walk ran the class through the test project. CI runs the full suite.

- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --no-build --filter FullyQualifiedName~PublishResumeTests` — 5 passed

`./bin/dev benchmark run interface-publish --base origin/master` — verdict `win`:

```json
{"schema":"dev-benchmark/v1","benchmark":"interface-publish","unit":"ns","base":{"ref":"origin/master","commit":"8638d8ba50e26b1780150fddca85a7f5fd088b77","dirty":false,"median":43.231,"mad":3.3837,"samples":30},"head":{"ref":"HEAD","commit":"46266e8b93d29fec18cd15801e6edb274d52f28c","dirty":true,"median":27.2907,"mad":3.8422,"samples":30},"ratio":0.6313,"noiseBand":0.1639,"verdict":"win"}
```

`./bin/dev benchmark run scoped-publish --base origin/master` — verdict `noise`:

```json
{"schema":"dev-benchmark/v1","benchmark":"scoped-publish","unit":"ns","base":{"ref":"origin/master","commit":"8638d8ba50e26b1780150fddca85a7f5fd088b77","dirty":false,"median":38.5906,"mad":0.9062,"samples":30},"head":{"ref":"HEAD","commit":"46266e8b93d29fec18cd15801e6edb274d52f28c","dirty":true,"median":38.6392,"mad":0.7874,"samples":30},"ratio":1.0013,"noiseBand":0.0316,"verdict":"noise"}
```

### After merging master

Merge commit `7ef8107` brings in 035-002. `EmitChain`, `ChainService`, `EmitChainStep`, and `EmitHandleReturn` match `origin/master` and sit in `mediator-emitter.chain.cs`. The combined `mediator-emitter.publish.cs` would have exceeded the 500-line cap, so that move keeps the cap without changing either design. Publish still resolves notification handlers from `HandlerCache` when the dispatcher already caches request handlers.

`./bin/dev build` — succeeded, 0 warnings, 0 errors.

Both generator projects are xunit, not Jaribu runfiles (no `#if !JARIBU_MULTI`). CI runs the full suite.

- `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --no-build` — 111 passed
- `dotnet test tests/timewarp-mediator-generators-tests/timewarp-mediator-generators-tests.csproj -c Release --no-build` — 53 passed

`ganda repo audit` — pass (recorded check set reused, `kanban-landed` rechecked). 1 passed, 0 failed, 0 warnings.

Smoke: `./bin/dev benchmark run interface-publish --base origin/master`, `./bin/dev benchmark run scoped-publish --base origin/master`, and `./bin/dev benchmark run state-pipeline --base origin/master`.

Expect: `interface-publish` verdict `win`, and `scoped-publish` and `state-pipeline` not `regression`.

`./bin/dev benchmark run interface-publish --base origin/master` — verdict `win`:

```json
{"schema":"dev-benchmark/v1","benchmark":"interface-publish","unit":"ns","base":{"ref":"origin/master","commit":"eb90693ff12f844b3a41fd844c7a41110670b1a0","dirty":false,"median":37.6089,"mad":0.536,"samples":30},"head":{"ref":"HEAD","commit":"7ef81074247d8279d8917aabfab9f6f1c84f5c24","dirty":false,"median":20.9605,"mad":0.572,"samples":30},"ratio":0.5573,"noiseBand":0.0313,"verdict":"win"}
```

`./bin/dev benchmark run scoped-publish --base origin/master` — verdict `noise`:

```json
{"schema":"dev-benchmark/v1","benchmark":"scoped-publish","unit":"ns","base":{"ref":"origin/master","commit":"eb90693ff12f844b3a41fd844c7a41110670b1a0","dirty":false,"median":38.7596,"mad":1.7865,"samples":30},"head":{"ref":"HEAD","commit":"7ef81074247d8279d8917aabfab9f6f1c84f5c24","dirty":false,"median":38.6184,"mad":1.4445,"samples":30},"ratio":0.9964,"noiseBand":0.0604,"verdict":"noise"}
```

`./bin/dev benchmark run state-pipeline --base origin/master` — verdict `noise`:

```json
{"schema":"dev-benchmark/v1","benchmark":"state-pipeline","unit":"ns","base":{"ref":"origin/master","commit":"eb90693ff12f844b3a41fd844c7a41110670b1a0","dirty":false,"median":83.1147,"mad":7.8042,"samples":30},"head":{"ref":"HEAD","commit":"7ef81074247d8279d8917aabfab9f6f1c84f5c24","dirty":false,"median":77.4193,"mad":2.4697,"samples":30},"ratio":0.9315,"noiseBand":0.1009,"verdict":"noise"}
```
