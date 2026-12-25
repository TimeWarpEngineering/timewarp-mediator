# Check behaviors on requests that another generator emits

## Description

Behaviors are not checked against requests that come from another generator. No repository of ours has such a request.

## Depends on

- 086
- 077

## Checklist

- [ ] After all generators have run, check each registered behavior against the real request type. Report one that would apply there but was not woven, and one that was woven but does not apply.
- [ ] Correct the Design sentence at `candidate-extractor.request-patterns.cs:11-12`.
- [ ] **Done when:** there is one test per kind of constraint.

## Constraints

- No org repository has such a request.
- **Why it depends on task 077:** this order was set here and was not challenged. The check needs the constraint rules that task 067 deletes from the analyzer. task 077 decides where those rules live, so task 087 does not have to bring a second copy back.
- In the backlog because no repository of ours has code that hits this.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T20 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-03 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
