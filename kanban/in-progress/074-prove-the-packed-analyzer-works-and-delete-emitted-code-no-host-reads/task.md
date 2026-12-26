# Prove the packed analyzer works and delete emitted code no host reads

## Description

No test shows that the analyzer still works once it is packed. The generator also emits members that nothing reads.

## Depends on

- 069
- 070
- 073

## Checklist

- [x] Add a second smoke build that sends a request through the wrong pipeline and must fail with TWM004. Correct the Design region in the smoke `program.cs`.
- [x] Delete `GeneratedMediatorAttribute`, the line that emits it, its assertions, and its text in the documents. Record the two MSBuild properties that Nuru reads as the detection contract.
- [x] Steven agreed (2026-12-25): delete the typed manifest members and point the smoke program and the two tests at the JSON.

## Constraints

- These are one task because all three edit the smoke program.
- It waits for task 070 and task 073 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T14 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-contracts-05, RR-contracts-04, RR-emission-05 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
