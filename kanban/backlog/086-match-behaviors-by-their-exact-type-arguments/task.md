# Match behaviors by their exact type arguments

## Description

A behavior can be applied to a request that it should not apply to. No repository of ours has such a constraint or registration.

## Depends on

- 067
- 085

## Checklist

- [ ] Compare constraints with `SlotMatches`, and reject `int?` for a `struct` constraint. Keep a constraint such as `IRequest<TResponse>` working.
- [ ] Weave a behavior registered as a closed generic only into the request and response it names.
- [ ] **Done when:** shape rows cover a constraint that is met, one that is not, and a closed registration beside a second request.

## Constraints

- No org repository has such a constraint or registration.
- **Check first:** the second challenge ran on the same model as the first for RR-discovery-02.
- In the backlog because no repository of ours has code that hits this.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T17 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-01, RR-discovery-02 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
