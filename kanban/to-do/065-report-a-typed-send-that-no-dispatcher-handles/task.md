# Report a typed Send that no dispatcher handles

## Description

A typed `Send` without a handler fails only when it runs, and the `NoHandlerException` message does not say what to look for.

## Depends on

- 061

## Checklist

- [ ] In a generator host, report a typed send when the generated dispatcher has no `Send` overload for that request. Stay silent when no dispatcher was generated, or when the request already has a TWM error.
- [ ] In a library, use `ResolveScope` when the request is not in the graph.
- [ ] Put the pipeline and the three likely causes in the `NoHandlerException` message, and correct its Design region.
- [ ] End the TWM004 description at "Use the matching sender." (`diagnostic-descriptors.cs:64`).
- [ ] **Done when:** compilation tests cover an unmarked request assembly, a scoped request sent from a library, and an undeclared request from another generator. A test covers the message from a scoped sender.

## Constraints

- **Watch for:** an editor may hold an older copy of the generated dispatcher. Check that no false error appears there.
- **Check first:** the second challenge ran on the same model as the first for RR-contracts-01.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T6 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-contracts-01, RR-contracts-03, RR-x-02 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
