# Let one property turn the generator off and write down the version rule

## Description

`TimeWarpMediatorGenerator=false` does not stop the generator, though our repositories expect it to. The rule that both packages have the same version is not written down.

## Depends on

- 070

## Checklist

- [x] Make `TimeWarpMediatorGenerator=false` stop emission and the generator's diagnostics. Add the missing condition to the props file.
- [x] Correct `documentation/migration.md:192`, which says `false` does not stop emission. `TimeWarpMediatorAssembly` keeps its meaning.
- [x] Write the version rule in the Design region of `mediator-generator.cs`.
- [x] **Done when:** a compilation test sets the property to `false` and gets no generated source and no TWM008.

## Constraints

- **After the next release, in other repositories:** about 16 build files in timewarp-ganda and timewarp-nuru can delete their copied target. One line of Nuru's Design region changes.
- It waits for task 070 because they edit the same files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T11 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-04, RR-contracts-06 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
