## Goal (implementer restatement)

Correct the documentation and delete the analyzer's leftover package files
- Delete the three finished migration sections. This also removes the wrong advice to Nuru at `migration.md:279-281`.
- Use `--prerelease` in every install command and write no version number.
- List diagnostic ids only in `documentation/diagnostics.md` and `SupportedDiagnostics`. Add the missing TWM013 row.
- Correct the statements in RR-contracts-11, and define "pipeline", "member assembly", and "host" in the glossary.
- Move the four shipped rows out of `AnalyzerReleases.Unshipped.md`.
- Delete the analyzer project's pack settings, readme, and unused workspace reference. Then run `dev pack`.
- **Done when:** a test checks that every descriptor id has a row in the `diagnostics.md` table. task 065, task 066, and task 085 may add ids, and each then needs a row.
- **Optional, from RR-analyzer-09:** `dev release` fails when the Unshipped file still has rule rows.
- Includes the merged RR-discovery-13 and RR-analyzer-11.
- It waits for task 062 and task 069 because they edit the same files.

- Merge origin/master into the task branch and resolve the four conflicts so that both changes stand.
- Run the tests that cover the merged files, commit and push.

- Merge origin/master into the task branch and resolve agent.md and documentation/overview.md so that both changes stand. Describe the code as it is on the merged tree. Commit and push.

- Merge the newest origin/master into the task branch and resolve so that both changes stand. Keep the parts 067 deleted from the symbol walk deleted, and keep what this card changed.
- Build, run the analyzer tests, commit and push. Make no other edits.

## Session

2026-12-26 — Integrated origin/master at c63890e6. Kept task 067’s reduced symbol walk and design comment. The deleted paragraph contained the stale diagnostic range corrected by task 070. Preserved the latest resume note from the task branch.

2026-12-26 — Merged origin/master at 6e11c935. Resolved agent.md and documentation/overview.md and retained the task branch’s resume note verbatim.

2026-12-26 — Address round 3 findings M5 and M6 on graph construction and the beta.14 build dependencies.

2026-12-26 — Resume with task 066 now merged alongside 065 and 073.

2026-12-26 — Implement task 070 in the claimed worktree.

The current install instructions use `--prerelease`. Historical release notes and release posts retain their original commands. The optional release guard is deferred because the shared DevCli package owns the release command.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:30:59Z

2026-12-26 — Resolved the four verification conflicts with origin/master. Preserved dispatch coverage and both catalog rows. Only TWM014 remains unshipped.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:33:10Z
- Conflict: verify found origin/master (ab4b80344) conflicting in documentation/diagnostics.md, source/timewarp-mediator-analyzers/AnalyzerReleases.Unshipped.md, source/timewarp-mediator-analyzers/diagnostic-descriptors.cs, source/timewarp-mediator-analyzers/request-handler-analyzer.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T01:31:03Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 4d67b21a-0ed8-46b2-99ff-07376651532b, max-turns 120, artifacts verdict.json — 2026-12-26T01:35:01Z

2026-12-26 — Address round 1 findings M1–M4 on migration links, the Nuru version, the compilation-end comment and the host dependency.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:36:54Z

2026-12-26 — Integrated origin/master through 185f1391. Kept the complete task history and clarified the two typed dispatch paths alongside the exception behavior from task 073.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:40:06Z
- Conflict: verify found origin/master (55a09ccde) conflicting in documentation/architecture.md; implement merges that commit and resolves (try 2 of 2) — 2026-12-26T01:36:58Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:47:55Z
- Implement oracle: implement-fix-4 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:51:20Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:01:36Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:07:14Z

## Results

Removed the completed State, Architecture and Nuru migrations, corrected the dispatch and analyzer documentation, and consolidated the diagnostic catalog. Added the missing generated request pattern row and an xUnit check against all shared descriptors, including generator-only rules. Moved four shipped rule changes into the release ledger and removed standalone analyzer packaging settings, its readme and the unused Workspaces dependency.

### How to validate

- `./bin/dev build` passed with zero warnings and zero errors.
- `tests/timewarp-mediator-analyzers-tests/diagnostic-documentation-tests.cs` compiled. This xUnit file has no `#if !JARIBU_MULTI` guard, so CI runs it. The original source-to-table comparison covered 10 distinct IDs.
- Smoke with `./bin/dev pack` passed. Expect exactly the contracts and generator packages, the analyzer inside the contracts package, and `package-pong` from the consumer.
- In CI, expect the documentation test to pass with the current table and fail with the missing ID if a descriptor row is removed.
- `ganda repo audit --fix` passed all 46 checks with no warnings.

### Verification fix

- `./bin/dev build` passed with zero warnings and errors after integrating origin/master.
- Smoke with the built xUnit assemblies below. These files lack a `#if !JARIBU_MULTI` guard. Expect all 11 descriptor IDs in the table and dispatch checks to respect scope and diagnostic precedence.
- `dotnet vstest tests/timewarp-mediator-analyzers-tests/bin/Release/net11.0/timewarp-mediator-analyzers-tests.dll` passed 55 tests across these files.
  - `analyzer-negative-tests.cs` passed.
  - `diagnostic-documentation-tests.cs` passed.
  - `generated-handler-analyzer-tests.cs` passed.
  - `request-handler-analyzer-tests.cs` passed.
  - `send-scope-analyzer-tests.cs` passed.
- `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:FullyQualifiedName~GeneratedHandlerTests.TypedSend_` passed all six cases in `generated-handler-tests.typed-send.cs`.
- `ganda repo audit --fix` passed all 46 checks with no warnings on the resolved tree.

#### Round 1 fixes

- `./bin/dev build` passed with zero warnings and errors. No test files changed or were named in the findings. The analyzer edit only moved a comment.
- Smoke with a comparison of the minimal host install commands and project references. Expect all three packages to match. This passed, as did checking the three migration summaries against the guide.
- `ganda repo audit --fix` passed all 46 checks with no warnings.

#### Architecture conflict resolution

- `./bin/dev build` passed with zero warnings and errors.
- Smoke the typed dispatch paths with the following xUnit tests. Expect direct handler calls without behaviors and private dispatch methods for behavior chains. No test reads the Markdown directly. These files have no `#if !JARIBU_MULTI` guard.
- `host-dispatch-tests.cs` passed 7 cases with `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:FullyQualifiedName~HostDispatchTests`.
- `type-switch-tests.cs` passed 7 cases with `dotnet vstest tests/timewarp-mediator-generators-compilation-tests/bin/Release/net11.0/timewarp-mediator-generators-compilation-tests.dll --TestCaseFilter:FullyQualifiedName~TypeSwitchTests`.
- `unit-value-task-tests.cs` passed 3 cases with `dotnet vstest tests/timewarp-mediator-generators-tests/bin/Release/net11.0/timewarp-mediator-generators-tests.dll --TestCaseFilter:FullyQualifiedName~UnitValueTaskTests`.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

#### Resume after task 066

- `./bin/dev build` passed with zero warnings and errors.
- Smoke with `dotnet vstest tests/timewarp-mediator-analyzers-tests/bin/Release/net11.0/timewarp-mediator-analyzers-tests.dll --logger:'console;verbosity=normal'`. Expect all descriptors in the catalog and correct Send and Publish checks. All 59 cases passed. These xUnit files lack the `#if !JARIBU_MULTI` guard and also run in CI.
- `analyzer-negative-tests.cs` passed 22 cases.
- `diagnostic-documentation-tests.cs` passed 1 case.
- `generated-handler-analyzer-tests.cs` passed 8 cases.
- `request-handler-analyzer-tests.cs` passed 7 cases.
- `send-scope-analyzer-tests.cs` passed 21 cases.
- `ganda repo audit --fix` passed with 45 checks passing and one warning about the separate live task 072 worktree.

#### Round 3 fixes

- M5. Smoke by tracing the compilation-end action in `RequestHandlerAnalyzer`. Expect request pattern checks before the generated-handler guard and graph access after it. Confirmed.
- M6. Compare the beta.14 Build section with `Directory.Packages.props`. Expect all seven tool pins to match. All matched. Nuru beta.31 permits Build.Tasks beta.4, so the notes describe the actual pins without claiming they are all minimums.
- `./bin/dev build` passed with zero warnings and errors. Only prose and a comment changed. Neither finding names a test file, so no targeted tests applied.
- `ganda repo audit --fix` passed all 46 checks with no warnings.

#### Resume after package workflow changes

- `./bin/dev build` passed with zero warnings and errors after reinstalling the merged CLI. Only documentation conflicts needed resolution. No targeted test files applied.
- Smoke by comparing both command tables with `package-set-check.cs`, `workflow-command.cs` and `workflow.yml`. Expect two packages and one Mediator symbol package, sample verification before packing, and release validation before Actions publishes. Confirmed.
- `ganda repo audit --fix` passed with 45 checks passing and one warning about a live claim without a usable worktree.

#### Resume after task 067

- `./bin/dev build` passed with zero warnings and errors after reinstalling the CLI.
- Smoke with `dotnet vstest tests/timewarp-mediator-analyzers-tests/bin/Release/net11.0/timewarp-mediator-analyzers-tests.dll --logger:'console;verbosity=normal'`. Expect the reduced symbol walk to preserve handler and scope checks and the catalog to cover every descriptor. All 59 xUnit cases passed. These files have no `#if !JARIBU_MULTI` guard.
- `analyzer-negative-tests.cs` passed 22 cases.
- `diagnostic-documentation-tests.cs` passed 1 case.
- `generated-handler-analyzer-tests.cs` passed 8 cases.
- `request-handler-analyzer-tests.cs` passed 7 cases.
- `send-scope-analyzer-tests.cs` passed 21 cases.
- `ganda repo audit --fix` passed with 45 checks passing and one advisory about the live task 076 kitchen being off origin-home.

### Review disposition

- Outcome: accepted-exceptions. Round 4 confirmed that 2572bfa3 fixes M5 and M6, and recorded one new nit, M7, as wontfix. Round 5 reviewed the two merges of origin/master (71fef71a and ef31359c) and raised nothing new.
- M7, `request-handler-analyzer.cs:24`: the Design comment says "when the host declares a generated handler", but the check also covers referenced member assemblies. The reviewer accepted it because the code is right and a comment word does not justify another fix pass. Suggested wording for the next edit of that file: "when the host or a member assembly declares a generated handler".
- Counts after 5 rounds with the `general` reviewer (effort 1): 0 open, 6 fixed (1 suggestion, 5 nits), 1 wontfix (nit).
- Records: `review/review-framework.md`, `review/disposition.md` and `review/round-1/` to `review/round-5/`.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
- Round 3: Blocked — open M5, M6
- Round 4: Done
- Round 5: Done
## Parked

2026-12-26 at verify: The task branch still conflicts with origin/master (c0a8de2d2) in source/timewarp-mediator-analyzers/message-graph-builder.cs, and the audit-fix budget is spent. Merge origin/master into the branch, resolve, and run ganda task work again.

No failing command output.
