## Session

2026-12-26 · Implementer · Task 077
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:28:28Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f2ff2f56-0c49-4d74-8e4e-b89125edcb58, max-turns 80, artifacts verdict.json — 2026-12-26T02:30:08Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T02:34:09Z

## Goal (implementer restatement)

Decide between one message graph and a test that compares two
The analyzer and the generator each build their own graph of messages, and nothing checks that they agree.
- Compare what is left of the symbol walk with the cost of running the generator's graph in the analyzer. Then do one of these:
  - Run the generator's graph in the analyzer, and delete the symbol walk.
  - Keep both, and add a test that runs both over the same sources and compares the results.
- Task 087 needs behavior constraint rules in the analyzer. That is an argument for the first option.
- If the choice is still contested then, it suits a `tw-consensus-debate` in that task.
- Task 086 in the backlog also changes behavior matching. The review put it first, but no repository of ours needs it, so this does not wait for it. Do not run the two at the same time.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

Task 058's T19 and RR-discovery-05 identified duplicate rules without establishing drift. After 065, 067 and 076, the three MessageGraphBuilder files total 715 lines, including symbol access and declared-handler checks. The remaining overlap covers inheritance, handler counts, scopes and diagnostics. The analyzer builds lazily and uses symbol identity for send and publish checks. It also sees types emitted by other generators when checking declared handlers.

CandidateGraph.Create consumes incremental facts, closes behaviors and emits source. Sharing it as written would require projecting the analyzer compilation into facts, recovering symbols for dispatch checks and doing emission work the analyzer cannot use. Splitting binding from emission would still require adapting the two phases of declared-handler discovery. Keep both and compare their common outputs. Task 087 can revisit extracting constraint matching when it needs that part of the generator. No behavior matching changes here.

The generator links its own copy of Membership and MembershipOptions. The project reference alias selects the analyzer's copy. The test calls its builder directly because the host analyzer defers TWM001–003 to the generator. The first smoke run caught a misplaced alias in embedded sources. It was removed before the passing run.

Round 1 fixes addressed M1 and M2. The marked library needs a listener for the scoped notification to appear in both graphs. The first run caught its absence (24/25). Added the scoped listener and recorded the decision to keep both graphs in the test file's Design region.

## Results

Kept both discovery paths and added tests that run them on the same Roslyn compilation. Eleven host shapes compare assembly membership, request scopes and notification scopes against the emitted manifest. The reference fixture checks that only the marked library joins the host and contributes its request and scoped notification. A derived handler inherits its concrete base binding once, while a different response produces TWM002. A separate fixture checks missing handlers, duplicate handlers and conflicting scopes, including diagnostic messages and locations.

### How to validate

- Smoke — Run the ShapeMatrixTests class in the generator compilation test project.
- Expect — All 25 cases pass. The negative fixture produces one each of TWM001, TWM002 and TWM003 on both paths.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.cs` is an xUnit file without a standalone JARIBU_MULTI guard. CI runs the project. Local smoke with `dotnet vstest tests/*compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:FullyQualifiedName~ShapeMatrixTests` passed 25/25.
- `tests/timewarp-mediator-generators-compilation-tests/shape-matrix-tests.sources.cs` contains the shared fixtures exercised by the same 25 cases. It has no standalone JARIBU_MULTI guard. Splitting it out resolved the initial 500-line audit failure.
- `ganda repo audit --fix` passed with 45 checks green, zero failures and one kanban-landed warning for the separate live task 074.

### Review disposition

- Two rounds, roster `general` (effort 1 in round 1, effort 3 in round 2), by reviewer-claude.
- Final counts: 1 suggestion fixed (M1), 1 nit fixed (M2), 0 open, 0 wontfix.
- Disposition: clean. Round 2 read the fix delta at 3334c773 and raised no new findings.
- Records: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.
