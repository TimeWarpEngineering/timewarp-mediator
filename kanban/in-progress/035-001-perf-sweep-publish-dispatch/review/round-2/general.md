# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix-pass delta `46266e8..3d46692` (product and docs): `tests/timewarp-mediator-generators-compilation-tests/publish-resume-tests.cs` (new), `documentation/architecture.md`, design regions of `source/timewarp-mediator-generators/mediator-emitter.cs` and `mediator-emitter.publish.cs`. Updated `task.md` `## Results`. Round 1 IDs M1 and M2 checked again against the current emitter.

## Summary

The fix pass adds tests only. It changes no product logic: the emitter edits are comment-only Design regions. `PublishResumeTests` builds a three-notification host (`DerivedNote : BaseNote, IAudited`). Each scenario runs through both `Publish<TNotification>` (reflection-closed generic) and `Publish(object)`. The tests reach the code M1 named: `EmitPublishFastTests` (`IsCompletedSuccessfully` check, try/catch → `ValueTask.FromException`) and `EmitPublishRest` (the `start` resume index). The architecture note and both design regions now state the notification-cache rule. No new defects.

## Re-verification of round 1

- **M1 (bug) — fixed.** I traced each test against the emitted shape in `mediator-emitter.publish.cs:104-190`:
  - (a) Incomplete: `DerivedHandler` returns `new ValueTask(Hold.Task)`, so case 0 goes to `Publish*Rest(pending, …, start: 1)`. The test asserts `IsCompleted == false` and events `[derived]` before release, then `[derived, base, audit]` after release. Each later handler runs once, in order. Both entry points are covered. `Reset` replaces `Hold` between entries.
  - (b) Synchronous throw: `Publish_BaseNote` has one handler, so it is not `async` and the throw reaches the fast-path `catch`. The test asserts no throw from the call, a completed but not successful task, the same exception instance, and `audit` not run.
  - (c) Faulted and canceled: `FromException` and `FromCanceled` fail `IsCompletedSuccessfully`, so the path goes to the rest method with `start: 2`. The await rethrows before case 2. The test asserts the same exception instance or cancellation token, and `audit` not run.
  - (d) Shared slot: in the `HandlerCache` text, the test counts `GetRequiredService<global::App.SharedHandler>` (emitted at `mediator-emitter.registration.cs:59`) as exactly 1 and asserts no suffixed `SharedHandler2` slot. Then it sends once and publishes on both entry points. `CacheSlots` (`mediator-emitter.cache.cs:56-72`) dedupes with one `seen` set across request and notification handlers, which matches the test.
  - Results now name `PublishResumeTests` and its scenarios. The earlier "cache shape" wording is corrected. Recorded: `--filter FullyQualifiedName~PublishResumeTests` 5 passed; build green; audit pass.
- **M2 (suggestion) — fixed.** `documentation/architecture.md:86-101` states that notification slots fill lazily from the same cache. It also states: a transient registration is one instance per scope on that dispatcher; a request+notification type has one shared slot; `Publisher_{Scope}` and an all-behaviors `Mediator` resolve on every publish. The `AddGeneratedMediator<TScope>` paragraph names `Sender_{Scope}.HandlerCache`. These match `NotificationCacheProperties` (`HasUnchainedRequest` gate). The design regions in `mediator-emitter.cs` and `mediator-emitter.publish.cs` say the same thing.

## Requirement 5 (re-measure on final head)

Both rows were re-measured with head `46266e8` dirty, which is the fix-pass tree before commit `3d46692`. That commit touches only tests, docs, and comments, so the generated mediator matches the measured tree. Results: `interface-publish` `win` (ratio 0.6313, noise band 0.1639) and `scoped-publish` `noise` (ratio 1.0013). Requirement 5 is met.

## Misread check

The fix pass added a second paragraph to `## Goal (implementer restatement)`. It restates round-1 M1/M2 scope and is consistent with the task. Not a misread.

## Issues

None.

No targeted command was run. Every claim comes from reading the delta, the emitter sources, and the kitchen record.
