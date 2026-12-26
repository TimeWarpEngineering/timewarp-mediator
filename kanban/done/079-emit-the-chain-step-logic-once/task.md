# Emit the chain step logic once

## Description

The generator repeats the same step code for every behavior chain.

## Depends on

- 078
- 074

## Checklist

- [x] Emit one private generic type that resolves a service and applies the reuse rule. Each step then calls it.

## Constraints

- **Decided by** `dev benchmark run state-pipeline`, `architecture-send`, and the one-send-per-scope row from task 078. If they get slower, keep the current code and record why.
- It waits for task 074 because they edit the same files.
- Task 085 in the backlog deletes a branch in the same file. Do not run the two at the same time.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T23 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-emission-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
