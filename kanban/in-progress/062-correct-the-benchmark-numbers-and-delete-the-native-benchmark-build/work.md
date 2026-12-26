## Goal (implementer restatement)

Correct the benchmark numbers and delete the native benchmark build
- Raise `Iterations` to 5,000,000 and correct the Design region (`metric-benchmark.cs:14-30`).
- Add the check from RR-hosts-01: time the loop twice in one process, and fail when the results differ too much.
- Return the `ValueTask<object?>` from the `object-send` row, without `.AsTask()`.
- Delete `aot-benchmark-runner.cs`, its project settings, every `BENCHMARK_AOT` condition, and the sentence at `agent.md:71`.
- Correct the MediatR version, the martinothamar lifetime, and the sample list at `agent.md:77`.
- **Watch for:** numbers from before and after this change cannot be compared. The harness itself changes.

## Session

2026-12-26. Checked task 058’s T3 findings against the claimed benchmark host.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T00:49:15Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 54aae147-fb9c-424b-bacf-f82efc761d59, max-turns 120, artifacts verdict.json — 2026-12-26T00:54:47Z

## Results

The metric host now averages two batches of five million calls in one process. It rejects a sample if the slower batch takes over 20% longer than the faster one. I chose that limit to catch large startup effects while allowing smaller timing fluctuations. Object send now returns its ValueTask directly. Removed the separate native benchmark build and corrected the comparison and sample documentation. Establish a fresh baseline before comparing results because the harness changed.

### How to validate

- `./bin/dev build` passed with zero warnings and errors.
- No standalone Jaribu tests changed. The benchmark sources have no `#if !JARIBU_MULTI` guard. The following smoke checks used the Release comparison executable.
- Smoke with `--metric interface-send` and `--metric object-send`. Expect one positive `ns=` line each and exit 0. Both passed (22.34 and 31.32 ns per call in these samples).
- Smoke with `--metric unknown`. Expect exit 1 and an unknown-row diagnostic. Passed.
- Smoke with `--metric state-pipeline`, pausing the process with SIGSTOP 1.65 seconds after launch and resuming with SIGCONT two seconds later. Expect exit 1 with both timings on stderr and no metric if the pause interrupts one batch. Passed (511.467 and 119.276 ns per call).
- Smoke with `--list flat`. Expect BenchmarkDotNet to list object send, both martinothamar rows and MediatR. Passed.
- `ganda repo audit --fix` passed with 45 checks passed, zero failures and one warning about the separate live task 060.

## Review

- Round 1: Blocked — open M1, M2, M3
