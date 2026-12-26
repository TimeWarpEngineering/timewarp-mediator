## Goal (implementer restatement)

- Add benchmark rows for many requests and for one send per scope.
- Add two rows: a send of the last of about 100 requests, and one send in a new scope through a chain.
- Change the emission only if the numbers justify it, and in a separate task.
- It waits for task 073 because they edit the same files.

## Session

Tasks 062 and 073 are done. Task 058 recommendation T22 and RR-emission-11 call for measurement only.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:51:42Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f9bc764b-e354-48be-a798-635611f1fefb, max-turns 120, artifacts verdict.json, disposition.md — 2026-12-26T01:56:14Z

## Results

Added two BenchmarkDotNet and dev CLI rows. `many-requests` sends Request100 through an isolated 100-request ISender switch. `one-send-per-scope` creates a DI scope, resolves the ClientPipeline sender, awaits one Increment through the same three behaviors as `state-pipeline`, then disposes the scope. Emission is unchanged. Single-machine smoke samples establish that both rows run. Any emission change needs separate evidence and a separate task.

### Review disposition

- Rounds: 1. Effort 2, roster `general`, reviewer claude-opus-5-6, reviewed commit 1cca53fb.
- Final counts: bug 0, suggestion 0, nit 1 (wontfix). Open 0.
- Disposition: `accepted-exceptions`. M1: the context regions in `dispatch-benchmarks.cs` do not mention the two new rows. Comment only; the row names and CLI descriptions carry the meaning.
- Stability check by the reviewer: 8 `--metric` samples of each new row on a loaded machine (load average 28 to 41). All 16 settled. `many-requests` gave 88 to 119 ns and `one-send-per-scope` gave 786 to 1028 ns.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

- `./bin/dev build` passed with zero warnings and errors after fixing fixture length and naming warnings.
- `dispatch-benchmarks.cs` is a BenchmarkDotNet fixture without a JARIBU_MULTI guard. Smoke with `dotnet run -c Release --project tests/timewarp-mediator-benchmarks-comparison -p:EmitCompilerGeneratedFiles=true -- --list flat`. Expect both TimeWarpGeneratedManyRequests and TimeWarpGeneratedOneSendPerScope. Both appeared.
- `many-requests.cs` is fixture data without a JARIBU_MULTI guard. Expect Request100 at case r99 in generated Sender_ManyRequests.g.cs. Confirmed.
- `many-request-handlers.cs` is fixture code without a JARIBU_MULTI guard. The many-requests smoke resolved the closed handler successfully.
- `metric-benchmark.cs` is a benchmark driver without a JARIBU_MULTI guard. Smoke with `dotnet run -c Release --no-build --project tests/timewarp-mediator-benchmarks-comparison -- --metric <row>` for each row. Expect one positive ns value and exit 0. Both passed, many-requests at 113.39 ns and one-send-per-scope at 628.91 ns.
- `./bin/dev benchmark list` showed both new rows after CLI self-install. Use a base containing these rows for comparisons.
- `ganda repo audit --fix` passed with 45 checks, zero failures and one non-blocking advisory.

## Review

- Round 1: Done
