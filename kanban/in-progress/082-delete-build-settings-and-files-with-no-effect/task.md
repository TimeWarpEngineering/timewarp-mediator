# Delete build settings and files with no effect

## Description

Several build settings and files do nothing.

## Checklist

- [ ] Delete the unread properties in `msbuild/repository.props`, `.agents/collaboration/readme.md`, and the unused `.gitignore` entries. Keep `RepositoryRoot` and the entries the audit requires.
- [ ] Delete `Deterministic`, the CS1701 and CS1702 entries in `NoWarn`, and the Source Link package.
- [ ] **Done when:** a pack from before and one from after carry the same repository commit and source mapping.

## Constraints

- **Check first:** the second challenge ran on the same model as the first for RR-tooling-08. The second bullet rests on SDK files that `disposition.md` read, and was not challenged.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T26 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-tooling-08 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
