# Share the declared-handler helpers and fix the handler lookup

## Description

Two referenced projects that define the same names can make the lookup find the wrong handler. The comparison code is repeated four times.

## Depends on

- 067

## Checklist

- [ ] Look the handler up in the request's own assembly (`message-graph-builder.handlers.cs:87`). The generator has the same lookup in `candidate-extractor.declared-handlers.cs`.
- [ ] Move the four repeated comparisons to one shared file. The generator project has to link it.
- [ ] Optional: delete the getter reader and move the tests to the constructor parameter. Add no `const` field reader for handler names.
- [ ] **Done when:** a compilation test covers two references that define the same names.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-analyzer-06.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T18 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-analyzer-03, RR-analyzer-05, RR-analyzer-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
