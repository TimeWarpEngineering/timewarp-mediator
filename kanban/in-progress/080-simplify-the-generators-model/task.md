# Simplify the generator's model

## Description

The generator's model has repeated types, parameters nobody reads, and support for a kind of host that does not exist.

## Depends on

- 076
- 071

## Checklist

- [ ] Use one entry type per request. Removing the unread parameter of `RequestModel` is the small first step.
- [ ] Give `EquatableArray` an indexer and a struct enumerator, and delete three helpers.
- [ ] Delete `Path`, rename `SpanStart`, and store the message model with its handlers. Add no new feature for a missing `Unit`.
- [ ] Correct the two attribute Design regions in RR-contracts-07. With `Path` gone, leave it out of the text.
- [ ] Steven agreed (2026-12-25): delete the syntax provider for hosts that declare their own runtime types.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-discovery-07 and RR-contracts-07.
- It waits for task 076 and task 071 because they edit the same files.
- Task 086 in the backlog also changes behavior matching. The review put it first, but no repository of ours needs it, so this does not wait for it. Do not run the two at the same time.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T24 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-07, RR-discovery-09, RR-discovery-10, RR-discovery-11, RR-contracts-07 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
