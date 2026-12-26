# Publish the packages that CI tested

## Description

The release builds the packages again and publishes those, not the ones that CI tested.

## Depends on

- 060
- 069

## Checklist

- [ ] In release mode, download the `Packages-*` artifact of the green push run, check the package set and the version, and push. Remove clean, build, and pack from release mode.
- [ ] Give the publishing key only to the push step. Update `documentation/overview.md:79-80`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T13 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-04 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
