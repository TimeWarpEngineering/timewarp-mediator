# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** `git diff master...HEAD` (head `d00c3be`), product commit `dbd9e50`, plus the kitchen `## Results` record.

## Summary

The change rewrites only `EmitChain` and its steps. A reference-type step resolves on every call
until two consecutive resolves return the same object. After that it publishes a volatile
`Step{n}Cached` delegate that reuses the stored instance. Value-type steps keep the old
per-call resolve. The chain constructor still resolves nothing. Public API and registrations
are unchanged. The implementation matches the goal restatement and the original task.
Recorded verdicts: `state-pipeline` `win` (ratio 0.499) and `architecture-send` `win` (0.660).

Checked and found sound:

- **Construction point.** The constructor only assigns `Next{n} = Step{n}`. A short-circuited
  step never resolves (`ShortCircuit_DoesNotConstructLaterSteps`).
- **Standard lifetimes.** Scoped and singleton return the same object, so reusing it after the
  second resolve gives the same instances as the per-call resolve. Transient never returns the
  same object twice, so it never swaps and keeps resolving on every call. Tests cover scoped,
  singleton, transient, a behavior that calls `next` twice under transient, a void (Unit) request,
  and a disposed scope.
- **Concurrency.** `Service{n}` is written before the volatile `Next{n}` swap, so a reader of
  `Step{n}Cached` sees a non-null service. Racing first calls on a transient can only overwrite
  the first instance. They cannot make two different objects compare equal. Each behavior gets
  `Next{n+1}` when it runs, so a swap during an awaited behavior does not affect it.
- **Disposal.** `Dispatch_*` still resolves the scoped chain on every Send, so a disposed scope
  throws `ObjectDisposedException` before the cached path runs.
- **Generated code.** The host file has `#nullable enable`, so `T? Service{n}` and `Service{n}!`
  compile. Nothing in the generated code needs a newer C# version than before.
- **Test assertion change.** In `generated-mediator-tests.cs`, `private readonly` became
  `private volatile` and a `Next0 = Step0;` check was added. The emitted shape changed on
  purpose, and Results says why. The check was not weakened.
- **A factory edge, accepted.** A custom factory that returns A, A, then B would get A on the
  third call. This is not a finding. The no-behavior `HandlerCache` path already resolves even a
  transient only once per scope (`mediator-emitter.cs` Design region), and the new Design text
  says a step reuses an instance only after a later resolve returns the same object.

## Issues

### Issue 1 — Severity: nit
- File: kanban/in-progress/035-002-perf-sweep-woven-pipeline-chain/task.md (`## Results`, Gates)
- Description: Requirement 4 says `./bin/dev test` is green. The record ran the compilation
  tests (106) and `timewarp-mediator-generators-tests` (53) in Release, but not the full
  `./bin/dev test` or `verify-samples`. The AOT sample has a woven behavior, so it builds this
  emission. The one test project that was skipped (`timewarp-mediator-analyzers-tests`) does not
  use the generator.
- Suggestion: Let the PR CI `workflow` (test, verify-samples, pack) be the gate, and check that
  it is green before merge, as the task checklist already says.
- Status: open
