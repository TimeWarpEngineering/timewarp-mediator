# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix-pass delta `54f946a..a09399b`

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 2 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: tests/timewarp-mediator-benchmarks-comparison/metric-benchmark.cs:52
- Description: The fixed 10,000-call warmup timed tier-0 code.
- Source: general (round 1)
- Disposition notes: Replaced with a 750 ms warmup, a 200 ms pause, a 250 ms warmup, then the timed loop. PGO stays on. `## Results` records before and after `ns=` values (`state-pipeline` about 1050 → about 152 ns; `interface-send` about 42 → about 28 ns). Verified in round 2.

### M2 — Severity: bug — Status: fixed
- File: documentation/release-notes/15.0.0.md:52
- Description: The unreleased notes linked the deleted baseline and claimed `--gate`.
- Source: general (round 1)
- Disposition notes: The link and the gate claim are gone. The historical numbers are kept with their commits and match the deleted file on `master`. The notes point to `dev benchmark run <name> --base <git-ref>`. Verified in round 2.

### M3 — Severity: suggestion — Status: fixed
- File: .github/workflows/workflow.yml:225
- Description: The weekly `HEAD`-vs-`HEAD` job read as a regression check.
- Source: general (round 1)
- Disposition notes: The workflow, agent.md, overview.md, and architecture.md now call it a plumbing smoke with a noise-band reading that does not fail on `regression`. Verified in round 2.

### M4 — Severity: nit — Status: fixed
- File: tools/dev-cli/benchmarks/mediator-benchmarks.cs:13
- Description: The Design note named the wrong failure point for an older base tree.
- Source: general (round 1)
- Disposition notes: Corrected. An earlier tree builds, then fails the first sample. The note states the minimum `--base`. Verified in round 2.

### M5 — Severity: nit — Status: fixed
- File: tools/dev-cli/services/repo-layout.cs:48
- Description: `GateTargetFramework` was named for the deleted gate.
- Source: general (round 1)
- Disposition notes: Renamed to `LibTargetFramework`. No remaining references. Verified in round 2.

## New findings

None.

## Out-of-scope observation (no ID)

- The historical 14.0 blog post and the v14 draft release notes link `blob/master/documentation/benchmarks/comparison-baseline.md`, which stops resolving after merge. A possible follow-up is to repin them to a commit permalink. This is not a round-2 finding.

## Duplicates / conflicts

- None. Single reviewer.
