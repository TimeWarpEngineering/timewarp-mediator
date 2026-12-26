# Keep one record per package in the dev CLI

## Description

The dev CLI lists the packages in several places that can disagree.

## Depends on

- 063

## Checklist

- [x] Replace the package lists with one record per package, with an empty `lib/` list for Generators. Delete the `checkVersionConfig.packages` override.
- [x] Keep the missing-package branch at `pack-command.cs:133-138`.
- [x] **Done when:** `dev pack` fails if the Generators package has a `lib/` folder.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-tooling-06.
- It waits for task 063 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T12 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
