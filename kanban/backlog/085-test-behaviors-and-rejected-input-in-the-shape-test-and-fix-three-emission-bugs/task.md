# Test behaviors and rejected input in the shape test and fix three emission bugs

## Description

The shape test does not cover behaviors or input that must be refused. Three bugs in the emitted code were found by reading it. No repository of ours has code that triggers them.

## Depends on

- 068

## Checklist

- [ ] Give a shape row an optional namespace and an optional list of expected TWM ids. `HostCompiler.CompileWithReferences` already takes a namespace.
- [ ] Add rows that register behaviors, then one row for each bug:
  - **RR-emission-01:** reject a behavior or handler that is not a class, with a new diagnostic. TWM010 does not fit. Then delete the value-type chain branch.
  - **RR-emission-02:** keep the nullable annotation on a response type, except inside `typeof`.
  - **RR-emission-03:** add `global::` at the eight places in `mediator-emitter.registration.cs`.

## Constraints

- No org repository has input that triggers these three bugs.
- **Check first:** the second challenge ran on the same model as the first for RR-emission-01 and RR-emission-03. Their final wording was not challenged.
- In the backlog because no repository of ours has code that hits this.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T16 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-x-01, RR-emission-01, RR-emission-02, RR-emission-03 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
