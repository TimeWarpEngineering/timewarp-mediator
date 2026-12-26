# Emit Dispatch methods only where they are used and tidy the main emitter

## Description

The generator emits methods that nothing calls, and one comment describes the wrong rules.

## Depends on

- 062
- 064

## Checklist

- [x] Call `OrderedRequests` from `EmitObjectSend`, and state the one-entry-per-request rule on `EmissionGraph`.
- [x] Correct lines 9-10 of `mediator-emitter.cs`, and leave each emitter's own rules in its own file.
- [x] Delete `ValueTask_ErgonomicsMatchTheMigrationPage`.
- [x] Steven agreed (2026-12-25): emit `Dispatch_*` only for requests with behaviors and make it private. Delete the benchmark row and the Design sentence.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-emission-04 and RR-emission-07.
- It waits for task 064 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T21 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-emission-04, RR-emission-07, RR-emission-09, RR-emission-12 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
