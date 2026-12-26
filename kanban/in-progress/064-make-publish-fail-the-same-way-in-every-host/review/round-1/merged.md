# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c8cf0e05cbc6026f02897baaef7f4bb4af1a290b..a01992a2197dd4c9e9dc6eaf6edd25e441ff11af
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:5

Violation. The release notes for the next version become false with this change. Trigger (produced): source/Directory.Build.props is at 15.0.0-beta.14, the newest tag is v15.0.0-beta.13, and commit abe29d4a changes the code TimeWarp.Mediator.Generators emits. Line 5 still says 'TimeWarp.Mediator.Generators is unchanged from 15.0.0-beta.13.' Impact: a consumer that catches a synchronous throw around an un-awaited Publish call sees different behavior after upgrading, while the notes say nothing changed. TimeWarp.State also has no notice that its logging gap is closed. Fix: replace line 5. Say that in a host with one notification type, a handler that throws before it returns a task, or a handler that cannot be resolved, now faults the ValueTask that Publish returns instead of throwing from the call, for both Publish overloads and as hosts with several notification types already did. Recurrence: a release check that fails when the notes say a package is unchanged but its source differs from the last tag (proposed, not existing).

### M2 — Severity: nit — Status: open

- Axis: general
- Location: documentation/architecture.md:96

Opportunity, documentation drift. Lines 96-99 say one bound notification returns that handler's ValueTask, and mention a throw before a task is returned only after introducing several bound notifications. That is the old split this task removes. The Design region in mediator-emitter.publish.cs:7-9 was updated, but this paragraph, which mirrors it, was not. Trigger (produced): anyone reading the page to learn how Publish fails in a host with one notification type. Impact: the reader concludes that a synchronous throw escapes the call there. Fix: state the failure rule first for every host (a synchronous throw during handler resolution or invocation faults the returned ValueTask), then describe forwarding for one notification and inline observation for several, matching the Design region. Recurrence: none needed beyond editing the document.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:101

Violation, constructed. One failure still differs by handler count: a synchronous OperationCanceledException. Trigger (constructed): a non-async handler calls cancellationToken.ThrowIfCancellationRequested() before returning a task. With one handler on the type, ValueTask.FromException gives a Faulted task. With two or more handlers, the async Publish_ method gives a Canceled task, whose Task.Exception is null. The same split already existed for hosts with several notification types (the catch in EmitPublishFastTests). Impact: a caller that inspects task status rather than awaiting sees two shapes; awaiting throws OperationCanceledException either way. A search of the notification handlers in timewarp-state and timewarp-architecture found no ThrowIfCancellationRequested call or throw statement, and the State caller passes no token. Fix if it ever matters: use one shared emitted helper that maps OperationCanceledException to a canceled ValueTask in both catch sites. Recurrence: an OperationCanceledException case in SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape. Constructed trigger, recorded once; does not block.

## Reviewer summary

I reviewed commit a01992a2, task 064, round 1 at effort 1. The code fix is correct, but two documentation findings are open, so this needs a fix pass.

When a host has a single notification type, both generated `Publish` overloads now catch a synchronous throw and return a faulted `ValueTask` carrying the original exception. The catch covers handler resolution as well as `Handle`. Named-pipeline publishers go through the same emitter, so TimeWarp.State's `store.cs:164` call, which uses `IPublisher<ClientPipeline>`, gets the fix once it takes the new package. Successful calls still forward the handler's task unchanged. The new test covers all three host shapes and both overloads.

**Open findings**
- **M1 (bug):** the unreleased 15.0.0-beta.14 release notes still say `TimeWarp.Mediator.Generators` is unchanged from beta.13. This change makes that false.
- **M2 (nit):** `documentation/architecture.md` still describes the failure rule only for hosts with several notification types.

**Recorded, not blocking**
- **M3 (nit, wontfix):** a handler that synchronously throws `OperationCanceledException` gives a canceled task when its type has two or more handlers, and a faulted task otherwise. I found no org handler that does this.

**Gates:** I ran no build, test or audit. The implementer recorded a passing `./bin/dev build` and `ganda repo audit --fix`. The new xUnit test is recorded as compiled, not run, which the walk's rules allow, so CI will be its first recorded run. Check that CI result before merging.

The goal restatement matches the task, so there is no misread to record. I changed no files.

## Reviewer detail

fix pass needed for open findings M1, M2
