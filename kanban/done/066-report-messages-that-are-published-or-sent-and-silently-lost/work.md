## Goal (implementer restatement)

Report messages that are published or sent and silently lost
Some arguments to `Publish` and `Send` reach no handler, and nobody is told.
- Report an argument to `Publish(object)` or `Send(object)` whose static type is a class or struct with no message interface. An argument typed `object`, or cast to it, stays allowed.
- Steven agreed (2026-12-25): also report a `Publish` in a generator host when the notification has handlers only in other pipelines.
- **Done when:** the rule for a wrong-pipeline `Publish` is written in the analyzer's Design region, and tests cover both reports.

## Session

2026-12-26. Checked task 058 decisions and findings against the analyzer after task 065.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:34:21Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session bd2dd938-f558-45f3-ab89-083aa55930bb, max-turns 120, artifacts verdict.json — 2026-12-26T01:37:02Z
- Fix pass for M1–M3. Document both build errors and test interface arguments and unscoped handlers in a generator host.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:39:17Z

## Results

The analyzer reports TWM015 when a class or struct without a message interface implicitly reaches the object overload of Send or Publish. In generator hosts, TWM016 reports Publish calls whose matching handlers all belong to other pipelines. Explicit object dispatch and notifications with no subscribers remain valid. The analyzer Design region and diagnostic guide document both rules. The beta.14 release notes explain how to resolve the new build errors.

### How to validate

- Smoke — Compile calls with a plain class and struct, then repeat with object variables and explicit object casts. Publish a derived notification through scoped and unscoped publishers with a base handler in one pipeline, then add a handler in the second pipeline. Publish an INotification and a concrete Note through a client publisher with only an unscoped Note handler, then add a client handler for another implementation.
- Expect — Only the implicit non-message calls produce TWM015. Only generator hosts produce TWM016, and only where handlers exist exclusively in other pipelines. Both client calls initially name the unscoped handler pipeline. After adding the client handler, only the concrete Note call fails.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-mediator-analyzers-tests/send-scope-analyzer-tests.cs` is an xUnit file without a standalone JARIBU_MULTI guard. CI runs it. Supplemental `dotnet vstest tests/timewarp-mediator-analyzers-tests/bin/Release/net11.0/timewarp-mediator-analyzers-tests.dll --TestCaseFilter:FullyQualifiedName~SendScopeAnalyzerTests` passed all 21 tests after the fix pass.
- `ganda repo audit --fix` passed with 45 checks passing, zero failures and one informational warning about the separate live task 070.

### Review disposition

- Outcome: accepted-exceptions after 2 rounds, effort 2, roster `general`. No finding is open.
- Fixed: M1 (suggestion, beta.14 release notes), M2 (nit, stale TWM004 text and id list), M3 (suggestion, TWM016 tests for an interface argument and an unscoped handler).
- Wontfix: M4 (nit). TWM016 can reject a valid `Publish` when the static type is an unsealed concrete base notification and only a derived type has a handler in the current pipeline. This is a constructed trigger: round 1 found no org repo with that shape. A cast to `object` avoids the error.
- Records: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
