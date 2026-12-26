# Publish every sample as a native binary and simplify the sample checks

## Description

Only some samples are checked as native binaries, and the check keeps a list of expected output by hand.

## Depends on

- 062
- 063
- 074

## Checklist

- [x] Do these in order:
  1. Set `PublishAot` in each executable sample project, publish all three in `verify-samples`, and add one notification to a sample. Do not set the property on the command line, because it breaks the `netstandard2.0` sample generator.
  2. Make the two silent samples print what they got, then delete the expected-output list.
  3. Delete the settings listed in RR-hosts-06. Keep the unconditional `Optimize` in the comparison project.
- [x] **Done when:** `dev build` and `dev verify-samples` pass.

## Constraints

- **Watch for:** CI gets two more native publishes. Their time was not measured.
- **Check first:** the second challenge ran on the same model as the first for RR-hosts-06. `disposition.md` added five more deletions after reading the SDK files. Those were not challenged.
- It waits for task 074 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T15 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-hosts-04, RR-hosts-05, RR-hosts-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
