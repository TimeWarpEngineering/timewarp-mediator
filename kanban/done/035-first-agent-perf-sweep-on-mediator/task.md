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

- [x] Confirm `./bin/dev benchmark list` names benchmarks and `run <name> --base origin/master` prints a verdict
- [x] Pick 1–2 separate components and create one child task per component (035-001, 035-002)
- [x] Walk each child with `ganda task work <id> --no-merge`
- [x] Each child ends with a `win` PR, or "no win" and no PR (both `win`)
- [x] Re-measure on the final head after review changes (035-001 re-measured after merging master)
- [x] Report PRs opened, merged, and closed; dollars spent; Steven's review minutes
- [x] Recommend on a weekly cadence and on the two open ganda 599 decisions

## Session

- Created: 3156381 (2026-11-11)
- Groomed: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)
- Run and report: 26041685-80a9-4d8f-921e-21b71fd8a077 (2026-12-03)

## Notes

- Eval: https://github.com/TimeWarpEngineering/timewarp-intel/blob/master/evaluations/2026-11-11-agent-perf-sweep.md
- Intel PR: https://github.com/TimeWarpEngineering/timewarp-intel/pull/123
- Fowler issue: https://github.com/dotnet/aspnetcore/issues/70219
- Fowler post: https://x.com/davidfowl/status/2117020540628340983
- Filed 2026-11-11 at Steven's request ("Yes, create the timewarp-mediator task for the first agent perf sweep using benchmark --gate.").
- why: Steven 2026-11-13, perf-sweep split across repos
- why: Steven 2026-12-03, backlog review: rewritten against `dev benchmark run --base` and `tw-perf-sweep`; the ganda 599 playbook wait, `--gate`, and the archived nuru 567 reference are gone
- The board moved this card to done when the second child finished, before this report was written. The report was added with a notes claim.
- why: Steven 2026-12-03 "yes write it up, review minutes about 10"

## Results

One run, two workers, 2026-12-02 to 2026-12-03 (UTC). Both children ended `win` and both PRs merged.

### The run

| Child | Component | PR | Benchmark | Base | Head | Ratio | Noise band | Verdict |
|---|---|---|---|---|---|---|---|---|
| 035-002 | Woven pipeline chain | [#143](https://github.com/TimeWarpEngineering/timewarp-mediator/pull/143) | `state-pipeline` | 152.5 ns | 76.1 ns | 0.50 | 0.025 | win |
| 035-002 | | | `architecture-send` | 106.7 ns | 70.3 ns | 0.66 | 0.040 | win |
| 035-001 | Publish dispatch | [#144](https://github.com/TimeWarpEngineering/timewarp-mediator/pull/144) | `interface-publish` | 37.6 ns | 21.0 ns | 0.56 | 0.031 | win |
| 035-001 | | | `scoped-publish` | 38.8 ns | 38.6 ns | 1.00 | 0.060 | noise |

035-001's row is its last measurement, on merge commit `7ef8107`, which contains both changes. `state-pipeline` against that base read `noise` (0.93, band 0.101), so the second merge did not undo the first win. The full verdict JSON is in each child's `## Results`.

### Report

| Item | Value |
|---|---|
| PRs opened | 2 |
| PRs merged | 2 |
| PRs closed unmerged | 0 |
| Steven's review minutes | about 10 (Steven's figure) |
| Reviewer cost (Claude Opus 5.5, API-equivalent on the Max plan) | 4.35 usd: 035-001 3.34 over three rounds, 035-002 1.01 over one round |
| Implementer cost (cursor, grok-4.7-high) | not measurable: the cursor API pool read 82.2% remaining at the start and after the run |
| Walk time | 035-002 30m41s to the park. 035-001 54m42s to the park, then 23m34s for the rework and merge |

Not counted: the session that picked the components, launched the walks and checked the verdicts, and the 038 conformance walk (reviewer 1.95 usd).

### What went wrong or cost time

- The 035-001 card named the wrong cause. The benchmark host has one unscoped notification, so it never entered the `async` `PublishTyped` path the card pointed at. The cost was a `GetRequiredService` per publish. The worker found that from the starting `noise` run. A brief should name the component and the benchmark, not a diagnosis.
- The two workers changed the same file (`mediator-emitter.publish.cs`). The second PR conflicted and needed a rework walk: merge master, re-measure, a third review round. That was 23 minutes and 1.15 usd of review that separate files or serial walks would not have cost.
- Two workers measured on one machine at the same time. One `interface-publish` run had a noise band of 0.164 against 0.03 to 0.04 when the machine was quiet. The verdict was still `win`, but a smaller win would have been lost.
- Both wins carried a lifetime judgment the verdict cannot see. #143 keeps a transient re-registration resolving per call, and a factory that returns the same object twice and a different one later stays on the first. #144 makes a transient notification handler one instance per scope on `Mediator`, as `HandlerCache` already does for request handlers. The task said no behavior change; Steven accepted both at the PR.
- No child ended "no win", so the no-PR ending was not exercised.

### Follow-ups the workers noted (not filed)

- `Dispatch_*` still resolves the scoped chain with `GetRequiredService` on every Send (`EmitDispatchMethods`).
- A scoped publisher with no unchained request still resolves its handler on every publish, which is why `scoped-publish` did not move.

### Recommendations

- **Cadence: not weekly for Mediator.** There are 11 benchmarks and this run took the two largest gaps. Do one more hand run on the two follow-ups above, then run on demand, when a benchmark is added or after a generator change. Decide the cross-repo cadence after jaribu 063, the second hand run.
- **Merge policy (ganda 599): stop at the PR.** The verdict proved speed in both PRs and said nothing about the lifetime trade in either. About 10 review minutes for two PRs is a low price for that check. Revisit auto-merge after a run where no PR needed a judgment call.
- **Routine placement (ganda 599): this run does not settle it.** The existing task walk carried both children to a merged win with no special case, which leans toward a TaskWork variant over a new routine. The deterministic no-win branch is the part a routine would add, and this run never reached it.
- **For the next sweep:** one worker at a time on a machine, or components in different files; briefs name the component and the benchmark only.

