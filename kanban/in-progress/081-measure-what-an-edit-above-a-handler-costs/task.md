# Measure what an edit above a handler costs

## Description

Editing a line above a handler may make the generator run again for everything. The cost is not known.

## Depends on

- 080

## Checklist

- [ ] Time the `Model` step in the architecture host (91 requests) for a one-line edit above a handler.
- [ ] Move locations out of the compared facts only if the time matters.
- [ ] **Done when:** the time is recorded, and an incrementality test states what an edit above a handler re-runs.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T25 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-08 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
