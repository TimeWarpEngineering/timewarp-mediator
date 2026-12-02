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

- [ ] Re-read the contract and shared plumbing from nuru 578
- [ ] Name Mediator's benchmarks and expose them through `dev benchmark list`
- [ ] Implement `dev benchmark run <name> --base <git-ref>` on the shared plumbing (same-run A/B, ratio, noise band, verdict)
- [ ] Retire the stored-baseline comparison under `documentation/benchmarks/` and `--gate` once `run --base` replaces it (delete outright, no compat shim)
- [ ] Update docs and keep the weekly hosted benchmark job off the PR path

## Goal (implementer restatement)

`TimeWarp.Nuru.DevCli` already owns `benchmark list` and `benchmark run <name> --base <git-ref>`, including the same-run sample loop and the JSON verdict (ratio, noise band, win / noise / regression). This repo still defines its own `benchmark` route, which records markdown under `documentation/benchmarks/` and fails `--gate` against those files. That route collides with the shared group, and the stored numbers are the part this task removes.

Done means:

- `dev benchmark list` prints Mediator's named rows (name, unit, one-line description), and `--json` prints the same set.
- `dev benchmark run <name> --base <git-ref>` is the shared command. It builds the named row at the base commit and at the working tree, and stdout is one `dev-benchmark/v1` object. Exit 0 when that object was printed.
- The local benchmark command, the gate parser, `--record` / `--gate` / `--aot`, and both baseline files are deleted. Nothing accepts the old flags.
- The comparison project still runs BenchmarkDotNet with no `--metric` argument, so a person can still see Mediator next to MediatR and martinothamar. That ranking is not a named benchmark: the contract's sample is one cost, and a ranking is not that cost. The named rows are the TimeWarp measurements from that same host.
- Docs describe list / run. The weekly benchmark job still does not run on a pull request.

## Session

- Created: 64677b22-d705-4b25-b537-4b53732bcb92 (2026-11-13)
- Groomed: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)

## Notes

- Eval: https://github.com/TimeWarpEngineering/timewarp-intel/blob/master/evaluations/2026-11-11-agent-perf-sweep.md
- why: Steven 2026-11-13, perf-sweep split across repos
- why: Steven 2026-12-03, backlog review: nuru 578 shipped, stale wait text removed, moved to to-do
