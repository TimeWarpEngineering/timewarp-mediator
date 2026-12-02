# Conform dev benchmark to the shared contract

## Description

Implement, size M. Make Mediator's `dev benchmark` conform to the shared dev-cli benchmark contract from nuru 578: `dev benchmark list`, `dev benchmark run <name> --base <git-ref>`, and a machine-readable verdict (ratio, noise band, win / noise / regression).

Mediator has the closest thing today: `tools/dev-cli/endpoints/benchmark-command.cs`, `dev benchmark --gate`, `tools/dev-cli/services/benchmark-gate.cs`, and baselines under `documentation/benchmarks/`. It compares against competitor libraries in the same run. Keep that comparison available as a named benchmark if it still earns its place. The base-vs-head A/B on one machine in one run is what the perf sweep needs, and the stored baselines are the part that goes.

Part of the cross-repo perf sweep, umbrella timewarp-ganda 599.

## Related

- nuru 578 (defines the shared contract and plumbing)
- mediator 035 (first manual perf sweep; runs after this task)
- ganda 599 (umbrella)

Nuru 578 is done. The shared `benchmark list` / `benchmark run --base` plumbing ships in `TimeWarp.Nuru.DevCli` from 4.0.0-beta.17, and this repo pins 4.0.0-beta.18 or later, so nothing blocks this task.

## Checklist

- [x] Re-read the contract and shared plumbing from nuru 578
- [x] Name Mediator's benchmarks and expose them through `dev benchmark list`
- [x] Implement `dev benchmark run <name> --base <git-ref>` on the shared plumbing (same-run A/B, ratio, noise band, verdict)
- [x] Retire the stored-baseline comparison under `documentation/benchmarks/` and `--gate` once `run --base` replaces it (delete outright, no compat shim)
- [x] Update docs and keep the weekly hosted benchmark job off the PR path

## Goal (implementer restatement)

`TimeWarp.Nuru.DevCli` already owns `benchmark list` and `benchmark run <name> --base <git-ref>`, including the same-run sample loop and the JSON verdict (ratio, noise band, win / noise / regression). This repo still defines its own `benchmark` route, which records markdown under `documentation/benchmarks/` and fails `--gate` against those files. That route collides with the shared group, and the stored numbers are the part this task removes.

Done means:

- `dev benchmark list` prints Mediator's named rows (name, unit, one-line description), and `--json` prints the same set.
- `dev benchmark run <name> --base <git-ref>` is the shared command. It builds the named row at the base commit and at the working tree, and stdout is one `dev-benchmark/v1` object. Exit 0 when that object was printed.
- The local benchmark command, the gate parser, `--record` / `--gate` / `--aot`, and both baseline files are deleted. Nothing accepts the old flags.
- The comparison project still runs BenchmarkDotNet with no `--metric` argument, so a person can still see Mediator next to MediatR and martinothamar. That ranking is not a named benchmark: the contract's sample is one cost, and a ranking is not that cost. The named rows are the TimeWarp measurements from that same host.
- Docs describe list / run. The weekly benchmark job still does not run on a pull request.

Fix pass for review round 1. The original list / run contract above stays. This pass makes the number and the docs match it:

- The named-row sample warms up by time, pauses so the tier-1 compile can install, warms up that installed code, then times the loop. Tiered PGO stays on, so `ns=` is a steady-state cost.
- The unreleased 15.0.0 notes keep the recorded comparison numbers with their commits, drop the deleted baseline link and the `--gate` claim, and point at `dev benchmark run <name> --base <git-ref>`. Released beta notes stay unchanged.
- The weekly job is a plumbing smoke of `interface-send` against `HEAD` (a commit compared with itself). The workflow and the docs say it prints a noise-band reading and does not fail when the verdict is `regression`.
- The dev-cli design note says an older base tree fails the first sample because it prints no `ns=` line, and that `--base` must be the commit that added `--metric` or a later commit.
- `RepoLayout.GateTargetFramework` is renamed to `LibTargetFramework`.

## Session

- Created: 64677b22-d705-4b25-b537-4b53732bcb92 (2026-11-13)
- Groomed: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)
- Implementation: 2026-12-03. Editing `tools/dev-cli/Directory.Build.props` made `package-pin-currency` apply, so the dev-cli pins moved to Nuru and Nuru.DevCli `4.0.0-beta.19` and Amuru and Amuru.Tools `3.0.0-beta.12`. DevCli's benchmark sources are the same bytes as beta.18. The cross-library BenchmarkDotNet table stays a manual `dotnet run` with no `--metric`; it is not a named benchmark, because the contract sample is one cost.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-02T18:06:20Z
- Review round 1: 2026-12-03, review oracle (claude, model claude-opus-5-5), effort 3, roster general, turn cap 200. Open: 2 bug, 1 suggestion, 2 nit (M1–M5 in `review/round-1/merged.md`). A fix pass is needed. No disposition yet. The goal restatement matches the task (no misread).
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c86f42a3-7e34-43da-b25e-d376b34fcc06, max-turns 200, artifacts general.md, merged.md — 2026-12-02T18:09:03Z
- Fix pass (review round 1, M1–M5): 2026-12-03. The named-row sample warms up by time so the timed loop runs tier-1 code with PGO left on. `LibTargetFramework` replaces `GateTargetFramework`. The unreleased 15.0.0 notes keep the recorded numbers and no longer link the deleted baseline or claim a gate. The weekly job is documented as a HEAD plumbing smoke that does not fail on `regression`.
- Review round 2: 2026-12-03, review oracle (claude, model claude-opus-5-5), effort 2, roster general, turn cap 120. M1–M5 fixed and no new findings. Disposition `clean`. No misread.

## Review

- Round 1: Blocked — open M1, M2, M3, M4, M5
- Round 1 fix pass: M1–M5 implemented on this branch.
- Round 2: Done
## Notes

- Eval: https://github.com/TimeWarpEngineering/timewarp-intel/blob/master/evaluations/2026-11-11-agent-perf-sweep.md
- why: Steven 2026-11-13, perf-sweep split across repos
- why: Steven 2026-12-03, backlog review: nuru 578 shipped, stale wait text removed, moved to to-do

## Results

`dev benchmark list` names eleven TimeWarp rows of the comparison host. `dev benchmark run <name> --base <git-ref>` is the shared command. The local `benchmark` route, `BenchmarkGate`, `--record`, `--gate`, `--aot`, and both files under `documentation/benchmarks/` are deleted. The weekly job still runs only on the Monday schedule and on `workflow_dispatch` mode `benchmark`. It is a plumbing smoke of `benchmark run interface-send --base HEAD` (a commit compared with itself). It prints a noise-band reading and does not fail when the verdict is `regression`.

The same comparison project with no `--metric` argument still starts BenchmarkDotNet, so the MediatR and martinothamar ranking can be run by hand. That ranking is not one of the eleven names.

Review round 1 fix pass: the named-row sample warms up for 750 ms, sleeps 200 ms so the tier-1 compile can install, warms up for 250 ms, then times 100,000 calls. Tiered compilation stays on. `documentation/release-notes/15.0.0.md` keeps the task 021-003 numbers (commit `c5e4a3a6a6155b6f5ed322379a59559be58fc69a`: interface send 8.243 ns and 24 B, state pipeline 131.117 ns and 0 B) and the 15.0.0-beta.9 `net11.0` numbers (commit `9815fa71fec6ce990965f33c808e6d4d03d91510`: interface send 12.932 ns and 24 B, void interface send 9.942 ns and 0 B, state pipeline 133.462 ns and 0 B), and points at `dev benchmark run <name> --base <git-ref>`. `RepoLayout.LibTargetFramework` is the pack lib folder.

`ns=` per call on this machine, three runs, default tiered compilation:

| Row | Before, 10,000-call warmup | After, time warmup |
|---|---|---|
| `interface-send` | 42.57, 41.82, 41.47 | 27.63, 31.30, 27.11 |
| `state-pipeline` | 1018.73, 1129.95, 1029.66 | 154.76, 153.14, 148.90 |

One after-run with `DOTNET_TC_CallCountingDelayMs=0`: `interface-send` 26.89, `state-pipeline` 159.35. One after-run with `DOTNET_TieredCompilation=0`: `interface-send` 14.31, `state-pipeline` 282.91. The default timed loop is no longer the tier-0 cost.

### Review disposition

- Rounds: 2. Round 1 was effort 3 and round 2 effort 2. Both used the roster general (claude-opus-5-5).
- Final counts: bug 2 fixed, suggestion 1 fixed, nit 2 fixed. 0 open, 0 wontfix.
- Disposition: `clean`.
- Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`, `review/disposition.md`.
- Optional follow-up, outside this review's scope: the 14.0 blog post and the v14 draft release notes link `blob/master/documentation/benchmarks/comparison-baseline.md`, which this branch deletes.

### How to validate

Smoke: `./bin/dev benchmark list`, then `./bin/dev benchmark run interface-send --base HEAD --samples 3 --warmup 1`.

Expect: the list starts with `interface-send` and `[ns]`. The run exits 0 and prints one JSON object whose `schema` is `dev-benchmark/v1` and whose `verdict` is `win`, `noise`, or `regression`.

On this dirty tree the run compared committed HEAD (10,000-call warmup) with the working tree (time warmup) and printed `verdict` `win` (ratio 0.8165, noise band 0.0676, base median 43.835 ns, head median 35.793 ns) for commit `54f946a65a9f0dd754bacb972e7ead852f819498`.

Gates:

- `./bin/dev build` — pass, 0 warnings, 0 errors.
- No test file was added or edited. `MetricBenchmark` and `RepoLayout` have no test file. `tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs` is project source, not a standalone Jaribu runfile (no `#if !JARIBU_MULTI`). `./bin/dev build` compiles that project. CI runs the suite.
- `ganda repo audit` — pass, 42 passed, 0 failed, 1 warning (`vscode-window-icon`).
- `./bin/dev benchmark run interface-send --base HEAD --samples 3 --warmup 1` — exit 0, `dev-benchmark/v1`, verdict `win`.
