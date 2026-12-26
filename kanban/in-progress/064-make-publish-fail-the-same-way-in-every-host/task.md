# Make Publish fail the same way in every host

## Description

A `Publish` with one handler can throw before it returns a task. Callers that watch the task, such as TimeWarp.State, then do not log the failure.

## Checklist

- [ ] Catch the throw on the single-handler path and return a faulted task (`mediator-emitter.publish.cs:40-48`, `:210-238`). Update the Design region at `:7-9`.
- [ ] **Done when:** one test runs a throwing handler in all three host shapes and gets a faulted task each time.

## Constraints

- This fixes the case in `timewarp-state` `store.cs:164-176`, which logs only the task's exception.
- **Check first:** the second challenge ran on the same model as the first for RR-emission-10.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T5 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-emission-10 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
