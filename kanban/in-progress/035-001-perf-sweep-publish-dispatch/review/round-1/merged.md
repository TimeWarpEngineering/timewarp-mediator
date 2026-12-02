# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: source/timewarp-mediator-generators/mediator-emitter.publish.cs:130
- Description: The new multi-type fast path (`EmitPublishFastTests` + `PublishTypedRest` / `PublishCoreRest` with the `start` resume index and the try/catch → `ValueTask.FromException`) replaces compiler `async` semantics, and the task requires that it not change which handlers run, their order, or how exceptions surface. No test reaches that path: all existing multi-type publish tests use synchronously completed handlers. The Results claim that the suites cover "the cache shape" is not backed by a test of notification slots.
- Suggestion: Add compilation tests on a multi-notification-type host, covering both `Publish<TNotification>` and `Publish(object)`. (a) An incomplete most-derived handler: every later handler runs once, in the same order. (b) A synchronous throw before a `ValueTask` is returned: `Publish` does not throw, the returned task faults, and later handlers do not run. (c) A faulted or cancelled `ValueTask` mid-sequence: the same fault surfaces and later handlers do not run. (d) A handler type that is both a request handler and a notification handler on a host with an unchained request: one shared slot, and dispatch works. Correct the Results coverage sentence.
- Source: general
- Disposition notes:

### M2 — Severity: suggestion — Status: open
- File: documentation/architecture.md:80
- Description: The docs still describe `HandlerCache` as request-only. They do not say that `Mediator` now resolves notification handlers from it, or that a host's transient override of a notification handler becomes one instance per scope on `Mediator`. `Publisher_{Scope}` and a `Mediator` with only chained requests still resolve per publish.
- Suggestion: Update `architecture.md` lines 80–89 and the `mediator-emitter.cs` design region with the notification-cache rule, the transient consequence, and the `Publisher_{Scope}` difference.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. One reviewer.

## Notes

- No targeted command was run. Every claim above comes from reading the diff, the emitter, the registration emitter, and the existing tests.
- Recorded gates: `./bin/dev build` green, generator compilation tests 98 passed, generator tests 53 passed, `ganda repo audit` pass, `interface-publish` `win` (ratio 0.5489), and `scoped-publish` `noise` (ratio 1.0214). These numbers were read from `## Results` and not re-run. Requirement 5 still applies: re-measure both rows on the final head after the fix pass.
- Misread check: the implementer's restatement matches the task. It says the comparison rows take the single-type path, and it moves the win to per-publish handler resolution. That is disclosed in `## Results`, so it is not a misread.
