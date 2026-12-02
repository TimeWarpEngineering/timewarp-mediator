# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues

### M1 — Severity: nit — Status: wontfix
- File: kanban/in-progress/035-002-perf-sweep-woven-pipeline-chain/task.md (`## Results`, Gates)
- Description: Requirement 4 asks for a green `./bin/dev test`. The record ran the two
  generator-related test projects (106 + 53 passed, Release), not the full `./bin/dev test` or
  `verify-samples`. The AOT sample builds the changed chain emission.
- Suggestion: Let the PR CI `workflow` run be the gate and check that it is green before merge.
- Source: general
- Disposition notes: wontfix (review oracle, 2026-12-03). The checklist already names PR CI as
  the full-test gate. CI `workflow` runs test, verify-samples, and pack. This walk stops at the
  PR (`--no-merge`), and CI must be checked before anyone calls it ready. The skipped test
  project does not use the generator. Re-running the gates here is not the reviewer's job.

## Duplicates / conflicts

- None. Single reviewer.

## Evidence

- No screenshots were listed under `evidence/`. This is a generator-only change with no UI.
