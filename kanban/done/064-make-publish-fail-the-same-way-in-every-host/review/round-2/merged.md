# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a01992a2197dd4c9e9dc6eaf6edd25e441ff11af..060791cfd263c41b2bced794b78ad15e3cd81359
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:5

Violation, fixed by 6960a9f8. The beta.14 release notes said TimeWarp.Mediator.Generators was unchanged from beta.13, which this task made false. Line 5 now says that in hosts with one notification type, both Publish overloads return a faulted ValueTask when handler resolution fails or the handler throws before returning a task, that the call itself could throw before, and that callers should await Publish inside the try block. This matches EmitSingleNotificationPublish.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: documentation/architecture.md:98

Opportunity, documentation drift, fixed by 6960a9f8. The page described a synchronous throw only for hosts with several bound notifications. It now states the rule for every host and both overloads first, then forwarding for one bound notification and inline observation for several, matching the Design region in mediator-emitter.publish.cs:7-9.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:101

Violation, constructed. One failure still differs by handler count: a synchronous OperationCanceledException. Trigger (constructed): a non-async handler calls cancellationToken.ThrowIfCancellationRequested() before returning a task. With one handler on the type, ValueTask.FromException gives a Faulted task. With two or more handlers, the async Publish_ method gives a Canceled task, whose Task.Exception is null. Impact: a caller that inspects task status rather than awaiting sees two shapes; awaiting throws OperationCanceledException either way. Round 1 found no org notification handler that does this. Fix if it ever matters: one shared emitted helper that maps OperationCanceledException to a canceled ValueTask in both catch sites. Recurrence: an OperationCanceledException case in SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

I reviewed commit 060791cf, task 064, round 2 at effort 1. Both open findings from round 1 are fixed, I found nothing new, and no findings are open.

The fix pass (6960a9f8) changed only documentation and the task's work record. I compared the new text with the emitter code.

- **M1 (bug), fixed:** the 15.0.0-beta.14 release notes no longer say `TimeWarp.Mediator.Generators` is unchanged. They now describe the new failure behavior and tell callers to await `Publish` inside the `try` block. Beta.14 is still untagged and is still the version on local master, so this is the right file.
- **M2 (nit), fixed:** `documentation/architecture.md` now states the failure rule for every host first, then describes one and several notification types. It matches the Design region in the emitter.
- **M3 (nit), wontfix:** a handler that synchronously throws `OperationCanceledException` still gives a canceled task when its notification type has two or more handlers, and a faulted task otherwise. Round 1 found no org handler that does this.

**Gates:** I ran no build, test or audit. The implementer recorded a passing `./bin/dev build` and `ganda repo audit --fix`. The new test is recorded as compiled, not run, so CI will be its first recorded run. Check that CI result before merging.

The goal restatement matches the task, so there is no misread to record. I added the review disposition (`accepted-exceptions`) to `## Results` in `work.md` and left it unstaged for the host. I did not write a separate `review/disposition.md`, because the host takes the disposition from this answer.
