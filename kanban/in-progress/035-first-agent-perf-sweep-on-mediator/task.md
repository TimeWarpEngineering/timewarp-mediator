# First agent perf sweep on Mediator

## Description

Implement, size M. Run the first agent perf sweep once on Mediator, by hand. Each worker takes one component, follows the `tw-perf-sweep` skill, and proves a win with `./bin/dev benchmark run <name> --base origin/master`. A PR opens only on a `win` verdict. Then report PRs opened, merged and closed, dollars spent, and Steven's review minutes, and decide on a weekly cadence.

This is step 2 of the cross-repo perf sweep, umbrella timewarp-ganda [599](https://github.com/TimeWarpEngineering/timewarp-ganda/blob/master/kanban/backlog/599-write-agent-perf-sweep-playbook-skill/task.md). It runs after mediator 038 gives this repo `dev benchmark list` and `dev benchmark run --base`.

Source: [Agent perf-sweep eval](https://github.com/TimeWarpEngineering/timewarp-intel/blob/master/evaluations/2026-11-11-agent-perf-sweep.md) ([timewarp-intel PR #123](https://github.com/TimeWarpEngineering/timewarp-intel/pull/123)). Option F, GREEN by Busara. Overall verdict REWORK (high): written rules run by hand on Mediator first, no automation until a manual run has worked 2 to 3 times.

## Requirements

1. Workers follow the `tw-perf-sweep` skill (flow 204). It holds the judgment rules: one component per task, no public API or behavior change, no unsafe code, pooling only when nothing leaks, re-measure on the final head, stop with "no win", no empty or retrigger commits, bench jobs off the PR path.
2. Run once, with 1–2 workers on separate components. Each worker is its own child task of this one, walked with `ganda task work`.
3. The verdict from `./bin/dev benchmark run <name> --base origin/master` decides. A PR opens only on `win`. `noise` or `regression` ends that child with "no win" in `## Results` and no PR.
4. Perf PRs stop at the open PR (`--no-merge`) for Steven's review. The auto-merge-on-win policy is an open decision in ganda 599. This run does not assume it.
5. After the run, report: PRs opened, merged, and closed; dollars spent; Steven's review minutes.
6. From that report, recommend whether to adopt a weekly cadence, and give Steven what he needs for the two open decisions in ganda 599 (merge policy, routine placement). Do not build the routine or the `ganda task wave` brief here.

## Out of scope

- Changing `dev benchmark` itself (mediator 038)
- The `perf-sweep` brief for `ganda task wave` (ganda 599-001) and the Taratibu perf-sweep routine (not filed)
- A Ramani PR-lifecycle state machine (killed in the eval)
- Sweeps on Jaribu, Nuru, Amuru, Terminal, or Flexbox (jaribu 063 is the second manual run)
- A Copilot cloud-agent path
- More than this one run

## Depends on

- 038

## Related

- mediator 038 (conform `dev benchmark` to the shared contract)
- nuru 578 (shared `dev benchmark` contract and plumbing, done)
- flow 204 (`tw-perf-sweep` skill, done)
- ganda 599 (umbrella, open decisions), ganda 599-001 (wave brief, after this run and jaribu 063)

## Checklist

- [ ] Confirm `./bin/dev benchmark list` names benchmarks and `run <name> --base origin/master` prints a verdict
- [ ] Pick 1–2 separate components and create one child task per component
- [ ] Walk each child with `ganda task work <id> --no-merge`
- [ ] Each child ends with a `win` PR, or "no win" and no PR
- [ ] Re-measure on the final head after review changes
- [ ] Report PRs opened, merged, and closed; dollars spent; Steven's review minutes
- [ ] Recommend on a weekly cadence and on the two open ganda 599 decisions

## Session

- Created: 3156381 (2026-11-11)
- Groomed: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)

## Notes

- Eval: https://github.com/TimeWarpEngineering/timewarp-intel/blob/master/evaluations/2026-11-11-agent-perf-sweep.md
- Intel PR: https://github.com/TimeWarpEngineering/timewarp-intel/pull/123
- Fowler issue: https://github.com/dotnet/aspnetcore/issues/70219
- Fowler post: https://x.com/davidfowl/status/2117020540628340983
- Filed 2026-11-11 at Steven's request ("Yes, create the timewarp-mediator task for the first agent perf sweep using benchmark --gate.").
- why: Steven 2026-11-13, perf-sweep split across repos
- why: Steven 2026-12-03, backlog review: rewritten against `dev benchmark run --base` and `tw-perf-sweep`; the ganda 599 playbook wait, `--gate`, and the archived nuru 567 reference are gone
