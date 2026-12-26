# Add benchmark rows for many requests and for one send per scope

## Description

The benchmarks do not cover a large set of requests, or one send in each new scope.

## Depends on

- 062
- 073

## Checklist

- [x] Add two rows: a send of the last of about 100 requests, and one send in a new scope through a chain.
- [x] Change the emission only if the numbers justify it, and in a separate task.

## Constraints

- It waits for task 073 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T22 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-emission-11 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
