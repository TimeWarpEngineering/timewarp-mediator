# Delete unused membership values and copied test helpers

## Description

Several membership values have no reader, and the tests carry copies of the same helpers.

## Checklist

- [x] Delete the five members listed in RR-analyzer-07, and `MembershipOptions.HostAssemblyName`.
- [x] Move the copied test helpers onto `HostCompilation`. Delete the unused `Load`, the test for the removed property, and its parameters in `HostCompiler`.

## Constraints

- `agent.md:114` is then correct as written.
- **Check first:** the second challenge ran on the same model as the first for RR-analyzer-07.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T9 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-analyzer-07, RR-discovery-12 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
