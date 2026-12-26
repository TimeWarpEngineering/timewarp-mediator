# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c8cf0e05cbc6026f02897baaef7f4bb4af1a290b..a01992a2197dd4c9e9dc6eaf6edd25e441ff11af
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: documentation/release-notes/15.0.0-beta.14.md:5

Violation. The release notes for the next version become false with this change. Trigger (produced): source/Directory.Build.props is at 15.0.0-beta.14, the newest tag is v15.0.0-beta.13, and commit abe29d4a changes the code TimeWarp.Mediator.Generators emits. Line 5 still says 'TimeWarp.Mediator.Generators is unchanged from 15.0.0-beta.13.' Impact: a consumer that catches a synchronous throw around an un-awaited Publish call sees different behavior after upgrading, while the notes say nothing changed. TimeWarp.State also has no notice that its logging gap is closed. Fix: replace line 5. Say that in a host with one notification type, a handler that throws before it returns a task, or a handler that cannot be resolved, now faults the ValueTask that Publish returns instead of throwing from the call, for both Publish overloads and as hosts with several notification types already did. Recurrence: a release check that fails when the notes say a package is unchanged but its source differs from the last tag (proposed, not existing).

### M2 — Severity: nit — Status: open

- Location: documentation/architecture.md:96

Opportunity, documentation drift. Lines 96-99 say one bound notification returns that handler's ValueTask, and mention a throw before a task is returned only after introducing several bound notifications. That is the old split this task removes. The Design region in mediator-emitter.publish.cs:7-9 was updated, but this paragraph, which mirrors it, was not. Trigger (produced): anyone reading the page to learn how Publish fails in a host with one notification type. Impact: the reader concludes that a synchronous throw escapes the call there. Fix: state the failure rule first for every host (a synchronous throw during handler resolution or invocation faults the returned ValueTask), then describe forwarding for one notification and inline observation for several, matching the Design region. Recurrence: none needed beyond editing the document.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-mediator-generators/mediator-emitter.publish.cs:101

Violation, constructed. One failure still differs by handler count: a synchronous OperationCanceledException. Trigger (constructed): a non-async handler calls cancellationToken.ThrowIfCancellationRequested() before returning a task. With one handler on the type, ValueTask.FromException gives a Faulted task. With two or more handlers, the async Publish_ method gives a Canceled task, whose Task.Exception is null. The same split already existed for hosts with several notification types (the catch in EmitPublishFastTests). Impact: a caller that inspects task status rather than awaiting sees two shapes; awaiting throws OperationCanceledException either way. A search of the notification handlers in timewarp-state and timewarp-architecture found no ThrowIfCancellationRequested call or throw statement, and the State caller passes no token. Fix if it ever matters: use one shared emitted helper that maps OperationCanceledException to a canceled ValueTask in both catch sites. Recurrence: an OperationCanceledException case in SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape. Constructed trigger, recorded once; does not block.

## Reviewer notes

I reviewed the emitter change, the new test, the implementer's record, and the task against its goal restatement and finding RR-emission-10 from task 058.

Correctness: EmitSingleNotificationPublish replaces two identical blocks and wraps the Publish_ call in try/catch, so a throw from handler resolution, the handler cache, or Handle becomes a faulted ValueTask with the same exception instance. Types with several handlers already used an async method, and hosts with several notification types already had an equivalent catch. EmitPublish has one call site, so Mediator and Publisher_{Scope} both get the change. That covers TimeWarp.State, which publishes through IPublisher<ClientPipeline> and logs only the task's exception. A null notification still throws ArgumentNullException directly, the same in every host. I found no test that pins the old emitted text.

Tests: the new test compiles a host for each of the three shapes, publishes through both the typed and object overloads, and checks for a faulted task carrying the same exception instance. That meets the task's 'Done when'. It covers a throw from Handle but not a failed resolution; both go through the same catch.

Record: build and audit are recorded as passing. The test is recorded as compiled only, as the walk's rules allow for a file that is not a standalone runfile, so CI must confirm it.

Conclusion: the code is sound and the restatement matches the task. Two documents were left behind by the change: the beta.14 release notes (M1) and architecture.md (M2). A canceled-versus-faulted difference for a synchronous OperationCanceledException is recorded as constructed and does not block (M3).
