# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2174c1bba79cc6fc8be346ddbd7fd3063f4b915b..5c0606c155ae6664cb488cb9e60e95d2aaf68025
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/mediator-emitter.chain.cs:5

Opportunity. The Design region does not record two decisions this change made: ChainStep<T>.Cached needs no volatile because the volatile write to Next publishes it, and it stores T directly because an object field with a cast made state-pipeline 5.74% slower. Trigger: a later edit removes volatile from Next or changes the field to object. Impact: an unsafe publish or a repeat of the measured regression; the current code is correct. Fix: add one sentence for each to the Design region. Recurrence: the state-pipeline benchmark row catches the second case; nothing checks the first. Wontfix: comment only, and work.md Notes already hold both reasons, so it does not justify a fix pass.

## Reviewer notes

Reviewed the emitter diff (mediator-emitter.chain.cs and mediator-emitter.publish.cs), the edited chain-lifetime test, the callers, the architecture document, the originating finding RR-emission-06 with recommendation T23, and the recorded Results.

Correctness: the shared struct is a non-readonly field, so Resolve changes it in place. It reads Cached once per call, stores only when Cached was null, and reports reuse only when the earlier and current instances are the same object, as the old per-step code did. The cached step is reachable only through the volatile Next delegate, which is written after Cached is seen non-null, so dropping volatile from Cached is safe. Value-type steps still resolve on every call through the static method. ChainStep is emitted once per dispatcher and only when a request has behaviors. The emitted syntax needs no newer language version than the file-scoped namespace already emitted.

Tests: the ReferenceEquals count now proves the logic is emitted once, which is stricter than the old check. The existing lifetime tests cover scoped, transient, singleton, short-circuit, disposed-scope and void cases. No check was weakened. The edited xUnit file was compiled but not run, and the record says CI runs it.

Plan: the change matches the task and its restatement, and the three deciding benchmark rows are recorded as noise. The slower first attempt is recorded with its reason. One comment-only nit, M1, is accepted as wontfix.
