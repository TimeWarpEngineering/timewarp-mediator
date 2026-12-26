## Goal (implementer restatement)

Simplify the generator's model
- Use one entry type per request. Removing the unread parameter of `RequestModel` is the small first step.
- Give `EquatableArray` an indexer and a struct enumerator, and delete three helpers.
- Delete `Path`, rename `SpanStart`, and store the message model with its handlers. Add no new feature for a missing `Unit`.
- Correct the two attribute Design regions in RR-contracts-07. With `Path` gone, leave it out of the text.
- Steven agreed (2026-12-25): delete the syntax provider for hosts that declare their own runtime types.

## Session

Verified the two same-model review findings against current sources. Tasks 071 and 076 are done and 086 is in backlog.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:35:36Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 57750fcd-3d60-4cca-ac6a-f6a1db34ca44, max-turns 120, artifacts verdict.json — 2026-12-26T02:38:04Z

## Results

The generator now keeps each request's handlers, response, scope, dispatch mode and diagnostic state together. Notification groups retain the message that supplied their handlers. Behavior matching indexes equatable arrays directly, and equal-order registrations follow assembly name and attribute index. Runtime checks use references only, so a host declaring its own runtime type can receive TWM008. Void handlers without a resolvable Unit no longer use the request as their response. The attribute Design regions describe the actual ordering and host membership rules.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and zero errors.
- `tests/timewarp-mediator-generators-compilation-tests/review-findings-tests.cs` is an xUnit source file without a `#if !JARIBU_MULTI` guard. CI runs it with the compilation suite.
- Expect the compilation suite to preserve scoped notifications, handler deduplication, diagnostic order and generic behavior matching. The obsolete host-declared runtime test was removed.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Review

- Round 1 (effort 2, roster `general`), commit 6e0efebf: 0 open, 0 fixed, 1 wontfix (M1, nit).
- M1 wontfix: `CandidateGraph.Create` lost the comment that says two-arity matches are listed first. Behavior is unchanged, and the rule is still written in `documentation/architecture.md` (Handler discovery) and in the analyzer's `message-graph-builder.handlers.cs`.
- No test run is recorded for this change. CI on the pull request is the first run of the test suites against it.
- Disposition: accepted-exceptions. Files: `review/review-framework.md`, `review/round-1/merged.md`.

## Review

- Round 1: Done
