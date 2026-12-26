# Delete the parts of the symbol walk that nothing reads

## Description

The analyzer collects facts about the code that nothing uses.

## Depends on

- 066

## Checklist

- [x] Delete the members listed in RR-analyzer-04, `Sanitize`, and behavior closing from the analyzer. This includes the merged RR-emission-08.
- [x] Keep the notification loop, request binding, the access test, TWM012, and `MembershipOptions.GeneratedNamespace`. task 065 needs that last one.
- [x] Delete `HostDeclaresPattern` and call `Check` directly. Keep `HostDeclaresGeneratedHandler`.
- [x] Move `ResolveScope` and `GetScopeFromAttributes` to one small shared file. Then remove the four graph links from `timewarp-mediator-generators.csproj:37-40`.

## Constraints

- **Effect on task 087:** this deletes the analyzer's constraint check. See task 087.
- **Check first:** the second challenge ran on the same model as the first for all three findings.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T8 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-analyzer-04, RR-analyzer-08, RR-discovery-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
