# Give every master commit a CI run

## Description

Some `master` commits never get a finished CI run. All pushes share one concurrency group, and GitHub cancels a waiting run when a newer push arrives. Give every push its own group.

This is recommendation T1 of the [repository review 058](../../in-progress/058-repository-review-of-timewarp-mediator/repo-review/recommendations.md), finding `RR-tooling-01`.

## Evidence

Checked on 2026-12-25:

- The group in `.github/workflows/workflow.yml` is workflow, event name and ref, so it is the same for every push to `master`. `cancel-in-progress` is false for pushes, but that protects only a run that has started.
- 18 of the last 100 push runs on `master` were cancelled, two of them on 2026-12-25.
- The comment at the top of the same file says every `master` commit gets a CI run and that the release check depends on it.

A merge can break `master` and the first red run then belongs to a later commit. A release tag on a cancelled commit fails the release check.

## Requirements

- Each push run gets its own concurrency group, by adding `github.run_id`. timewarp-nuru already does this.
- Pull requests keep one group per pull request, and a newer push there still cancels the older run.

## Checklist

- [x] Give each push its own group
- [x] `ganda repo audit` passes
- [ ] After the merge, confirm that two pushes close together both get a finished run

## Notes

- The review's T1 also removed Dependabot's NuGet updates (`RR-tooling-03`). Task 059 settled that on 2026-12-25 with `open-pull-requests-limit: 0`, and pull request 151 is closed, so it is not part of this task.

## Session

- Created: c83e423b-394b-4f0a-9583-af70dfdd65e9 (2026-12-25)
