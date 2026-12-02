# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch vs `master` (merge base `c64d918`): the four generator files under `source/timewarp-mediator-generators/` and the task.md record.

## Summary

The change does two things. (1) On a dispatcher that already emits `HandlerCache` (the unscoped
`Mediator` with at least one unchained request), notification handlers now get cache slots and
`Publish_*` reads them through `LiveCache()` instead of calling `GetRequiredService` per publish.
That caching is what produced the recorded `interface-publish` `win` (37.8 → 20.8 ns); `scoped-publish`
reads `noise`. (2) The multi-type `PublishTyped` / `PublishCore` methods lose `async`: each match
calls `Publish_*` inside try/catch, observes a successfully completed `ValueTask` inline, and hands
anything else to a new `PublishTypedRest` / `PublishCoreRest` async method that resumes at
`start = caseIndex + 1`. No benchmark row exercises (2); the comparison host has one notification type.

I traced the generated code by hand. The resume index is correct (`start <= caseIndex` runs every
later case once and no earlier one), a synchronous throw is captured with `ValueTask.FromException`,
the pending `ValueTask` is consumed exactly once, and every notification handler has a slot in
`handlerProperties` (`CacheSlots` adds all of `notification.HandlerTypes`, deduped against request
handlers). `NotificationCacheProperties` is non-null only when `HasUnchainedRequest(requests)`, and
the only dispatcher with both send and publish is `Mediator`, so `LiveCache()` is always emitted
when it is referenced. Handlers are registered scoped by `AddGeneratedMediator`, so the cache does
not change lifetimes for default registrations. Risk is moderate: the hand-unrolled async path is
the riskiest new logic and has no test.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-mediator-generators/mediator-emitter.publish.cs:130
- Description: The task's hard constraint is that a fast path "cannot change which handlers run, their order, or how exceptions surface." `EmitPublishFastTests` / `EmitPublishRest` replace compiler-generated `async` semantics with a hand-written resume index and try/catch, but no test exercises them. Every existing multi-type publish test (`TypeSwitchTests.DerivedNotification_ReachesBaseAndInterfaceHandlers`, `UnboundDerivedNotification_ReachesEveryBoundSupertype`, `GeneratedMediatorTests.Publish_DeliversToBaseTypeHandlers_MostDerivedFirst_InDisplayNameOrder`) uses handlers that return `default`, so they only take the inline branch. An off-by-one in `start`, a dropped `await pending`, a missing catch, or a second consumption of `pending` would all stay green. The Results line "The generator suites cover delivery order and the cache shape" overstates coverage: `host-dispatch-tests.cs:33` checks that `class HandlerCache` exists, not that notification handlers have slots or that `Publish_*` reads them.
- Suggestion: Add compilation tests (for example in `type-switch-tests.cs` with a hierarchy host) that, on a host with several bound notification types, cover for both `Publish<TNotification>` and `Publish(object)`: (a) a most-derived handler that returns an incomplete task (`await Task.Yield()`) followed by base and interface handlers. Assert all run once, in the same order. (b) A handler that throws synchronously before returning a `ValueTask`. Assert `Publish` returns without throwing, the returned task faults with that exception, and later handlers do not run. (c) A handler that returns a faulted or cancelled `ValueTask` mid-sequence. Assert the same fault surfaces and later handlers do not run. (d) On a host with an unchained request, a notification handler that is also a request handler. This is the shared slot. Assert the generated source has one slot and dispatch works. Correct the Results coverage sentence to match.
- Status: open

### Issue 2 — Severity: suggestion
- File: documentation/architecture.md:80
- Description: `architecture.md` still describes `HandlerCache` as request-only and does not say that `Mediator` now resolves notification handlers from it. That matters for a host that re-registers a notification handler as transient after `AddGeneratedMediator`. Before this change each publish got a new instance. Now `Mediator.Publish` reuses one instance per scope when that `Mediator` caches request handlers. `Publisher_{Scope}`, and a `Mediator` whose requests all have behaviors, still resolve per publish. For default (scoped) registrations nothing observable changes. The design region in `mediator-emitter.cs` says notification handlers use the cache, but not this lifetime consequence or the Mediator / Publisher difference. The request path already documents the transient caveat at `architecture.md:83`.
- Suggestion: Extend the `HandlerCache` paragraph (lines 80–84) and the `Publish<TNotification>` paragraph (lines 86–89) to say that the unscoped `Mediator` resolves notification handlers from the same scoped cache when it caches request handlers, that a transient override becomes one instance per scope there, and that `Publisher_{Scope}` still resolves per publish. Add the same lifetime clause to the design region of `mediator-emitter.cs`.
- Status: open
