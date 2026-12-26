## Goal (implementer restatement)

- Make Publish fail the same way in every host.
- Catch the throw on the single-handler path and return a faulted task (`mediator-emitter.publish.cs:40-48`, `:210-238`).
- Update the Design region at `:7-9`.
- One test runs a throwing handler in all three host shapes and gets a faulted task each time.
- This fixes the case in `timewarp-state` `store.cs:164-176`, which logs only the task's exception.
- Check first because the second challenge ran on the same model as the first for RR-emission-10.

## Session

2026-12-26. Checked task 058 recommendations T5, decisions and disposition RR-emission-10 against the current emitter. Both overloads still directly forward the lone notification. Its single-handler method can throw during resolution or Handle, while multiple handlers use async and multiple notification types have a catch.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:01:53Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session be8d575e-0f14-449c-9be8-ecbeb60b4c7c, max-turns 80, artifacts verdict.json — 2026-12-26T01:03:44Z

- Fix pass 2 addressed M1 in the beta.14 upgrade notes and M2 in the architecture guide. Both now describe synchronous failures during handler resolution and invocation.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:05:17Z

## Results

Both generated Publish overloads now catch synchronous failures when dispatching a single notification type and return a faulted ValueTask. Callers such as TimeWarp.State can observe the original exception through the task. Successful calls still forward the handler's ValueTask directly. The beta.14 release notes explain where callers should await Publish to catch failures.

### How to validate

- Smoke — Run `SynchronousThrow_FaultsBothPublishOverloads_InEveryHostShape` in the generator compilation suite for one handler, two handlers on one type, and handlers on two notification types.
- Expect — Both typed and object Publish return a faulted ValueTask in each host. Awaiting it yields the same InvalidOperationException instance the handler threw.

### Gates

The same gates cover implementation and the documentation fix pass. The fix pass changed no test files.

- `./bin/dev build` passed with zero warnings and zero errors.
- `tests/timewarp-mediator-generators-compilation-tests/publish-resume-tests.cs` compiled. This xUnit file has no `#if !JARIBU_MULTI` guard and is not a standalone runfile. CI runs it.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Review disposition

- Two rounds at effort 1, roster `general`. Disposition: `accepted-exceptions`, 0 open.
- M1 (bug) and M2 (nit) are fixed by commit 6960a9f8.
- M3 (nit) is `wontfix`: a handler that synchronously throws `OperationCanceledException` gives a canceled task when its notification type has two or more handlers, and a faulted task otherwise. The trigger is constructed. Round 1 found no org handler that does this. Decided by the reviewer.
- Artifacts: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
