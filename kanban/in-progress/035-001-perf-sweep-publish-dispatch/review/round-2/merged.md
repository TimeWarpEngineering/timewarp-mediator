# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: tests/timewarp-mediator-generators-compilation-tests/publish-resume-tests.cs
- Description (round 1): no test reached the multi-type fast path or its resume path.
- Disposition notes: The fix pass added `PublishResumeTests`. It covers an incomplete handler, a synchronous throw, a faulted handler, and a canceled handler on both `Publish<TNotification>` and `Publish(object)`, plus the shared request/notification `HandlerCache` slot. Results report 5 passed. The Results coverage sentence is corrected. Verified by reading against `EmitPublishFastTests` and `EmitPublishRest`.
- Source: general

### M2 — Severity: suggestion — Status: fixed
- File: documentation/architecture.md:86
- Description (round 1): the docs described `HandlerCache` as request-only.
- Disposition notes: The architecture note and the design regions in `mediator-emitter.cs` and `mediator-emitter.publish.cs` now state the notification-cache rule, the transient-per-scope consequence, the shared slot, and that `Publisher_{Scope}` and an all-behaviors `Mediator` have no cache. This matches `NotificationCacheProperties`.
- Source: general

## New findings

None.

## Duplicates / conflicts

- None. One reviewer.

## Notes

- No targeted command was run.
- Recorded gates on the fix-pass head, read from `## Results` and not re-run: `./bin/dev build` green; `PublishResumeTests` 5 passed; `ganda repo audit` pass (42 passed, 1 warning, `vscode-window-icon`); `interface-publish` `win` (0.6313); `scoped-publish` `noise` (1.0013). Requirement 5 is met: the fix commit does not change generated code.
