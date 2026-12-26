# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 185f1391712646512f7d11e303333bbf6edd8fd1..dd592dfade8e1559a84b84f069a4b9150b4f0f82
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: .github/workflows/workflow.yml:114

Violation. The release stops publishing the symbol package. Trigger (produced): every release. source/Directory.Build.props:23-24 sets IncludeSymbols with snupkg, so pack writes TimeWarp.Mediator.<version>.snupkg. The CI log of push run 51878921746 shows it created, and it is in the local artifacts/packages. The ci job uploads only artifacts/packages/*.nupkg, which does not match .snupkg, so Packages-<run number> has no symbols. Before this change the publish job packed locally, and dotnet nuget push sent the sibling .snupkg automatically. Release run 50848498147 logs 'Pushing TimeWarp.Mediator.15.0.0-beta.13.snupkg to https://www.nuget.org/api/v2/symbolpackage'. After this change the publish job pushes from the downloaded artifact, where that file is absent. PackageSetCheck.Validate (tools/dev-cli/services/package-set-check.cs:27) looks only at *.nupkg, so nothing fails. Impact: consumers silently lose symbols for TimeWarp.Mediator, and the published set is not the set CI packed. Fix: also upload artifacts/packages/*.snupkg in the Upload Artifacts step. Keep the push of *.nupkg, which sends the sibling symbol package. Recurrence: record on RepoLayout.Package whether a package ships symbols (TimeWarp.Mediator yes, Generators no), and make PackageSetCheck require exactly the expected .snupkg files as well as the .nupkg files, so pack and release both fail when one is missing or extra. Update the package-set text in documentation/overview.md to match.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: agent.md:26

Opportunity (documentation drift caused by this change). Trigger (produced): the command table that every agent session loads still says 'Release mode: clean → build → pack → check-version → push' for dev workflow. Impact: a reader expects ./bin/dev workflow --mode release to build and push, but it now only validates the packages already in artifacts/packages and runs check-version. Fix: replace that sentence with the new behavior, for example 'Release mode: check the package set in artifacts/packages (downloaded from the green push run in CI) → check-version. GitHub Actions does the download and the push.' Recurrence: none needed beyond the edit.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: documentation/overview.md:82

Violation, constructed. The text says that if the artifact is expired, rerun push CI for that commit and retry the release. The artifacts of run 590 expire after 90 days (expires_at 2027-03-26). From memory, GitHub allows a rerun only within 30 days of the original run; web lookup was denied in this session, so that limit is not confirmed. If it holds, an expired artifact can never be recovered by a rerun. Trigger (constructed): releasing or break-glass republishing a commit more than 90 days old, which no org release was shown to do. Impact: the documented recovery would not work. Fix if the text is touched: say to rerun push CI for a missing artifact, and to release from a new version bump once the artifact has expired. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 1 review of dd592dfa. The publish job now selects the successful push run for the tagged commit and downloads that run's Packages-<run number> artifact. It validates the package names and embedded identities, runs check-version, logs in through OIDC, and pushes with the key scoped to the push step only. This matches the task and recommendation T13 from task 058, and the goal restatement is not a misread.

One bug needs a fix pass. Releases used to publish TimeWarp.Mediator's symbol package (.snupkg) next to the .nupkg. The CI artifact uploads only *.nupkg, so the next release would silently ship without symbols (M1). Also, the dev workflow row in agent.md still describes the old rebuild-and-push release (M2). A nit about the recovery text for an expired artifact is recorded as wontfix because its trigger is constructed (M3).

I did not run the build, tests, audit or hooks. I read the diff, the recorded Results, the logs of real CI run 590 and the last successful release run, the local artifacts/packages folder, the pinned DevCli check-version source, and Nuru's current promotion service. Web lookups were denied in this session, so the GitHub rerun time limit cited in M3 is from memory and not confirmed. I added a short Review section to work.md and left it unstaged.

Remaining risk: the real download and push path has only been exercised with a mocked gh, as the implementer's Results state. The first real release is its first live test.

## Reviewer detail

fix pass needed for open findings M1, M2
