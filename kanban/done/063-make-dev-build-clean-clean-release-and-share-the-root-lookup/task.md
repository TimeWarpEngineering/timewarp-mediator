# Make dev build --clean clean Release and share the root lookup

## Description

`dev build --clean` cleans another configuration than the one it builds, so the old Release output stays. Five commands also repeat the lookup of the repository root.

## Depends on

- 060

## Checklist

- [x] Add `.WithConfiguration("Release")` to the clean step (`build-command.cs:81-84`). Keep the flag.
- [x] Add one `TryFindRoot` for the five commands. Add no shared helper for the quiet run or the timeout.
- [x] Correct the three comments in RR-tooling-10. The one at `workflow.yml:79` should name the pull request classifier, which needs the full history.
- [x] **Done when:** `dev build --clean` removes the Release output before it builds.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-tooling-02, RR-tooling-09, and RR-tooling-10. The final wording of RR-tooling-10 was not challenged. Neither was the classifier reason, which `disposition.md` added.
- It waits for task 060 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T4 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-02, RR-tooling-09, RR-tooling-10 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
