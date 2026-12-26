## Goal (implementer restatement)

Report a typed Send that no dispatcher handles
- In a generator host, report a typed send when the generated dispatcher has no `Send` overload for that request. Stay silent when no dispatcher was generated, or when the request already has a TWM error.
- In a library, use `ResolveScope` when the request is not in the graph.
- Put the pipeline and the three likely causes in the `NoHandlerException` message, and correct its Design region.
- End the TWM004 description at "Use the matching sender." (`diagnostic-descriptors.cs:64`).
- **Done when:** compilation tests cover an unmarked request assembly, a scoped request sent from a library, and an undeclared request from another generator. A test covers the message from a scoped sender.
- **Watch for:** an editor may hold an older copy of the generated dispatcher. Check that no false error appears there.
- **Check first:** the second challenge ran on the same model as the first for RR-contracts-01.

## Session
- 2026-12-26 Resolve the host compiler conflict with origin/master at 51570deb and retain task 065 validation history.

2026-12-26 Implement task 065 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:13:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 43b57b1f-59c0-43fe-85ea-327f25374cd3, max-turns 120, artifacts verdict.json — 2026-12-26T01:17:12Z

- Fix pass 2 addressed M1 and M2 by sharing the current pattern analysis with dispatch coverage. A failed expansion defers checks for generated member requests only. M4 updates the upgrade guidance and carries forward the upstream Publish paragraph without merging. M5 uses the named suites and samples because this walk reserves the full test command for CI.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:21:23Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:24:03Z
- Conflict: verify found origin/master (331511f5d) conflicting in tests/timewarp-mediator-generators-compilation-tests/host-compiler.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T01:21:27Z

## Review

- Round 1: Blocked — open M1, M2, M4, M5
- Round 2: Done
## Notes

Task 058 marked the second challenge of RR-contracts-01 as degraded because both rounds used the same model. I checked the current generator and analyzer and reproduced the two gaps in compilation tests. The analyzer uses Roslyn's generated-code classification to distinguish peer output from new handwritten bindings while an editor holds older dispatcher output. Ordinary member declarations remain under the generator's existing diagnostics.

## Results

TWM014 reports concrete typed sends that the generated dispatchers miss when a request comes from an unmarked assembly or another generator. Current pattern declarations prevent duplicate TWM014 errors and clear stale reports before dispatcher regeneration. Libraries now check the request's declared scope when no binding is visible. A runtime dispatch failure names the pipeline and points to scope, assembly membership and generated request declarations.

### How to validate

- Smoke by compiling a host that sends an unmarked or undeclared generated request. Expect TWM014 at the invocation, with no extra error for a missing ordinary handler or a stale dispatcher.
- Smoke by sending a scoped request through the wrong library sender. Expect TWM004. Box the request to exercise the runtime fallback and expect the sender pipeline and all three causes.
- `./bin/dev build` passed with zero warnings and errors after correcting diagnostic punctuation and variable naming.
- The changed xUnit files lack `#if !JARIBU_MULTI`. CI runs them as projects. Local smoke checks used `dotnet vstest <built assembly> --TestCaseFilter:FullyQualifiedName~<class>` sequentially.
- `tests/timewarp-mediator-analyzers-tests/analyzer-test-helper.cs` compiled and exercised through SendScopeAnalyzerTests.
- `tests/timewarp-mediator-analyzers-tests/send-scope-analyzer-tests.cs` passed all 17 SendScopeAnalyzerTests cases.
- `tests/timewarp-mediator-generators-compilation-tests/generated-handler-tests.cs` passed all 12 GeneratedHandlerTests cases.
- `tests/timewarp-mediator-generators-compilation-tests/generated-handler-tests.typed-send.cs` passed all three typed-send cases in that class after the line-cap split.
- `tests/timewarp-mediator-generators-tests/scoped-pipeline-tests.cs` passed all 9 ScopedPipelineTests cases.
- `ganda repo audit --fix` passed after splitting the compilation tests. 45 passed, zero failed, one advisory for the live task 068.

#### Fix pass 2

- Smoke by editing a host with a generated request while retaining its old dispatcher. Expect adding the pattern to clear TWM014 immediately. Expect only TWM013 for an invalid placeholder and only TWM002 for competing handlers.
- `./bin/dev build` passed with zero warnings and errors.
- These xUnit files have no `#if !JARIBU_MULTI` guard. CI runs the projects. Sequential local checks used `dotnet vstest <Release/net11.0 assembly> --TestCaseFilter:FullyQualifiedName~<class>` with the five compilation classes joined by OR. All 62 compilation cases passed.
- `generated-handler-tests.typed-send.cs` passed in GeneratedHandlerTests, including all three regressions.
- `generated-handler-tests.cs` passed in GeneratedHandlerTests.
- `host-compiler.cs` compiled and supplied the generator host options for the stale dispatcher case.
- `generated-request-pattern-tests.cs` passed in GeneratedRequestPatternTests.
- `host-dispatch-tests.cs` passed in HostDispatchTests.
- `generated-mediator-tests.cs` passed in GeneratedMediatorTests.
- `generator-diagnostics-tests.cs` passed in GeneratorDiagnosticsTests.
- `send-scope-analyzer-tests.cs` passed all 17 SendScopeAnalyzerTests cases.
- `scoped-pipeline-tests.cs` passed all 9 ScopedPipelineTests cases.
- `./bin/dev verify-samples` passed, including NativeAOT, generated requests and named pipelines.
- `ganda repo audit --fix` passed all 46 checks with no warnings.

#### Integration with origin/master at 51570deb

- Smoke the stale dispatcher case with the shared namespace-only options provider. Expect TWM014 to clear when the pattern appears. Dispatch coverage now gets the host assembly directly from Roslyn because task 068 removed it from Membership.
- `./bin/dev build` passed with zero warnings and errors after fixing CS1061 on the removed property.
- The xUnit files lack the `#if !JARIBU_MULTI` guard. CI runs them as projects. Local checks ran sequentially.
- `host-compiler.cs` was exercised by the compilation suite via `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll`. All 117 tests passed.
- `generated-handler-tests.typed-send.cs` passed in that suite with the updated provider call.
- `send-scope-analyzer-tests.cs` passed in `dotnet vstest tests/timewarp-mediator-analyzers-tests/bin/Release/net11.0/timewarp-mediator-analyzers-tests.dll`. All 54 tests passed.
- `ganda repo audit --fix` passed 45 checks with zero failures and one advisory for the live task 069.

### Review

- Round 1 (effort 2, roster `general`, claude-opus-5-6) reviewed 2eb12efd. Open: M1 and M2 (bug), M4 and M5 (suggestion). Wontfix: M3 (nit, constructed trigger). No disposition yet; a fix pass is needed. Findings are in `review/round-1/`.
- Round 2 (effort 3, roster `general`, claude-opus-5-6) reviewed the changes from 2eb12efd to e1d10c52. No new findings.
- Final counts: 0 open. Fixed: M1 and M2 (bug), M4 and M5 (suggestion). Wontfix: M3 (nit).
- Disposition: `accepted-exceptions`. M3 is a closed generic request with no handler. No org repo has one, so it is recorded once and does not block.
- Paths: `review/review-framework.md`, `review/round-2/merged.md`.
