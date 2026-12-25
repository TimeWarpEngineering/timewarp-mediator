# Correct the documentation and delete the analyzer's leftover package files

## Description

The documents hold finished migration steps, wrong statements and version numbers that go stale. The analyzer project still has files from when it was a package of its own.

## Depends on

- 062
- 069

## Checklist

- [ ] Delete the three finished migration sections. This also removes the wrong advice to Nuru at `migration.md:279-281`.
- [ ] Use `--prerelease` in every install command and write no version number.
- [ ] List diagnostic ids only in `documentation/diagnostics.md` and `SupportedDiagnostics`. Add the missing TWM013 row.
- [ ] Correct the statements in RR-contracts-11, and define "pipeline", "member assembly", and "host" in the glossary.
- [ ] Move the four shipped rows out of `AnalyzerReleases.Unshipped.md`.
- [ ] Delete the analyzer project's pack settings, readme, and unused workspace reference. Then run `dev pack`.
- [ ] **Done when:** a test checks that every descriptor id has a row in the `diagnostics.md` table. task 065, task 066, and task 085 may add ids, and each then needs a row.
- [ ] **Optional, from RR-analyzer-09:** `dev release` fails when the Unshipped file still has rule rows.

## Constraints

- Includes the merged RR-discovery-13 and RR-analyzer-11.
- It waits for task 062 and task 069 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T10 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-contracts-08, RR-contracts-09, RR-contracts-10, RR-contracts-11, RR-analyzer-09, RR-analyzer-10 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
