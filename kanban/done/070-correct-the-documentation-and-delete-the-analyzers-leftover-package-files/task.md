# Correct the documentation and delete the analyzer's leftover package files

## Description

The documents hold finished migration steps, wrong statements and version numbers that go stale. The analyzer project still has files from when it was a package of its own.

## Depends on

- 062
- 069

## Checklist

- [x] Delete the three finished migration sections. This also removes the wrong advice to Nuru at `migration.md:279-281`.
- [x] Use `--prerelease` in every install command and write no version number.
- [x] List diagnostic ids only in `documentation/diagnostics.md` and `SupportedDiagnostics`. Add the missing TWM013 row.
- [x] Correct the statements in RR-contracts-11, and define "pipeline", "member assembly", and "host" in the glossary.
- [x] Move the four shipped rows out of `AnalyzerReleases.Unshipped.md`.
- [x] Delete the analyzer project's pack settings, readme, and unused workspace reference. Then run `dev pack`.
- [x] **Done when:** a test checks that every descriptor id has a row in the `diagnostics.md` table. task 065, task 066, and task 085 may add ids, and each then needs a row.
- [ ] **Optional, from RR-analyzer-09:** `dev release` fails when the Unshipped file still has rule rows.

## Constraints

- Includes the merged RR-discovery-13 and RR-analyzer-11.
- It waits for task 062 and task 069 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T10 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-contracts-08, RR-contracts-09, RR-contracts-10, RR-contracts-11, RR-analyzer-09, RR-analyzer-10 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.

## Resume note

2026-12-26

```text
The branch conflicts with origin/master because tasks 065 and 073 merged. First merge origin/master into the task branch and resolve documentation/diagnostics.md, AnalyzerReleases.Unshipped.md, diagnostic-descriptors.cs and request-handler-analyzer.cs so that both changes stand: the diagnostics that task 065 added and this task's corrections. Run the tests that cover the merged files, commit and push. The earlier review findings are fixed, so do not reopen them unless the merge brings one back. Tasks 066 and 072 are running beside this one, so finish without wider edits.
```

2026-12-26

```text
Master moved again while this card waited to merge. The branch conflicts with origin/master only in agent.md and documentation/overview.md. First merge origin/master into the task branch and resolve those two files so that both changes stand: describe the code as it is on the merged tree. Commit and push. Every earlier review finding is fixed and approved, so do not reopen them unless the merge brings one back. Make no other edits.
```

2026-12-26

```text
Master moved again (067 merged) while this card waited to merge. The branch conflicts with origin/master only in source/timewarp-mediator-analyzers/message-graph-builder.cs. First run git fetch, then merge the newest origin/master into the task branch and resolve so that both changes stand: keep the parts 067 deleted from the symbol walk deleted, and keep what this card changed. If another file conflicts by then, resolve it the same way. Build, run the analyzer tests, commit and push. Every earlier review finding is fixed and approved, so do not reopen them unless the merge brings one back. Make no other edits.
```
