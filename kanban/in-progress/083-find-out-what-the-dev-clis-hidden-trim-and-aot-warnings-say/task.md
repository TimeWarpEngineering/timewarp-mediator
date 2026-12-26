# Find out what the dev CLI's hidden trim and AOT warnings say

## Description

The dev CLI hides two warnings with a comment that says they do not apply. They do.

## Checklist

- [x] Remove IL2026 and IL3050 from `NoWarn` in `tools/dev-cli/Directory.Build.props`, run `self-install`, and record what is reported.
- [x] Fix what is real. For anything still hidden, give the reason in the comment. The current comment says the codes do not apply, and they do.
- [x] Eight of the nine org repositories checked hide these two codes, so the result belongs in the fleet template too. That change is TimeWarpEngineering/timewarp-ganda#936.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T27 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-11 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.

## Resume note

2026-12-26

```text
The blocker is resolved. The fleet-template item is now its own card, TimeWarpEngineering/timewarp-ganda#936, and the checklist item in task.md is ticked with that reference. Remove the Blocked section from work.md and point its Fleet template section at that card. The mediator change itself is complete, so make no other edits.
```
