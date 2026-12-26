# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a01992a2197dd4c9e9dc6eaf6edd25e441ff11af..060791cfd263c41b2bced794b78ad15e3cd81359
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: documentation/release-notes/15.0.0-beta.14.md:5

Violation, fixed by 6960a9f8. The beta.14 release notes said TimeWarp.Mediator.Generators was unchanged from beta.13, which this task made false. Line 5 now says that in hosts with one notification type, both Publish overloads return a faulted ValueTask when handler resolution fails or the handler throws before returning a task, that the call itself could throw before, and that callers should await Publish inside the try block. This matches EmitSingleNotificationPublish.

### M2 — Severity: nit — Status: fixed

- Location: documentation/architecture.md:98

Opportunity, documentation drift, fixed by 6960a9f8. The page described a synchronous throw only for hosts with several bound notifications. It now states the rule for every host and both overloads first, then forwarding for one bound notification and inline observation for several, matching the Design region in mediator-emitter.publish.cs:7-9.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:101

Violation, constructed. One failure still differs by handler count: a synchronous OperationCanceledException. Trigger (constructed): a non-async handler calls cancellationToken.ThrowIfCancellationRequested() before returning a task. With one handler on the type, ValueTask.FromException gives a Faulted task. With two or more handlers, the async Publish_ method gives a Canceled task, whose Task.Exception is null. Impact: a caller that inspects task status rather than awaiting sees two shapes; awaiting throws OperationCanceledException either way. Round 1 found no org notification handler that does this. Fix if it ever matters: one shared emitted helper that maps OperationCanceledException to a canceled ValueTask in both catch sites. Recurrence: an OperationCanceledException case in SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

I reviewed the delta since round 1: commit 6960a9f8, which changes documentation/architecture.md, the beta.14 release notes and work.md, plus the host's kitchen commits. No source or test file changed after a01992a2.

I checked each new documentation statement against mediator-emitter.publish.cs. The single-notification path wraps the Publish_ call in a try/catch in both overloads, so failed handler resolution and a synchronous throw from Handle both fault the returned ValueTask. The path for several notification types already had the same catch, observes completed handlers inline, and awaits an incomplete one before running the rest in order. The architecture page and the release notes both describe this correctly. A search of the other documentation, the readme and the samples found no text that still describes the old behavior.

The release note is in the right file: the newest tag is v15.0.0-beta.13, and local master is still at version 15.0.0-beta.14. The commits on master that this branch lacks change no documentation, source or test files.

The work record covers the fix pass: build and audit are recorded as passing, and the new xUnit test as compiled only, so CI must confirm it. The goal restatement matches the task.

Conclusion: M1 and M2 are fixed, M3 stays wontfix as a constructed trigger, and there are no new findings.
