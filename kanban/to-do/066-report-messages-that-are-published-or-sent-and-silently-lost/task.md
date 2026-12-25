# Report messages that are published or sent and silently lost

## Description

Some arguments to `Publish` and `Send` reach no handler, and nobody is told.

## Depends on

- 065

## Checklist

- [ ] Report an argument to `Publish(object)` or `Send(object)` whose static type is a class or struct with no message interface. An argument typed `object`, or cast to it, stays allowed.
- [ ] Steven agreed (2026-12-25): also report a `Publish` in a generator host when the notification has handlers only in other pipelines.
- [ ] **Done when:** the rule for a wrong-pipeline `Publish` is written in the analyzer's Design region, and tests cover both reports.

## Constraints

- It waits for task 065 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T7 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-analyzer-12, RR-contracts-02 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
