# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 185f1391712646512f7d11e303333bbf6edd8fd1..dd592dfade8e1559a84b84f069a4b9150b4f0f82
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: .github/workflows/workflow.yml:114

Violation. The release stops publishing the symbol package. Trigger (produced): every release. source/Directory.Build.props:23-24 sets IncludeSymbols with snupkg, so pack writes TimeWarp.Mediator.<version>.snupkg. The CI log of push run 51878921746 shows it created, and it is in the local artifacts/packages. The ci job uploads only artifacts/packages/*.nupkg, which does not match .snupkg, so Packages-<run number> has no symbols. Before this change the publish job packed locally, and dotnet nuget push sent the sibling .snupkg automatically. Release run 50848498147 logs 'Pushing TimeWarp.Mediator.15.0.0-beta.13.snupkg to https://www.nuget.org/api/v2/symbolpackage'. After this change the publish job pushes from the downloaded artifact, where that file is absent. PackageSetCheck.Validate (tools/dev-cli/services/package-set-check.cs:27) looks only at *.nupkg, so nothing fails. Impact: consumers silently lose symbols for TimeWarp.Mediator, and the published set is not the set CI packed. Fix: also upload artifacts/packages/*.snupkg in the Upload Artifacts step. Keep the push of *.nupkg, which sends the sibling symbol package. Recurrence: record on RepoLayout.Package whether a package ships symbols (TimeWarp.Mediator yes, Generators no), and make PackageSetCheck require exactly the expected .snupkg files as well as the .nupkg files, so pack and release both fail when one is missing or extra. Update the package-set text in documentation/overview.md to match.

### M2 — Severity: suggestion — Status: open

- Location: agent.md:26

Opportunity (documentation drift caused by this change). Trigger (produced): the command table that every agent session loads still says 'Release mode: clean → build → pack → check-version → push' for dev workflow. Impact: a reader expects ./bin/dev workflow --mode release to build and push, but it now only validates the packages already in artifacts/packages and runs check-version. Fix: replace that sentence with the new behavior, for example 'Release mode: check the package set in artifacts/packages (downloaded from the green push run in CI) → check-version. GitHub Actions does the download and the push.' Recurrence: none needed beyond the edit.

### M3 — Severity: nit — Status: wontfix

- Location: documentation/overview.md:82

Violation, constructed. The text says that if the artifact is expired, rerun push CI for that commit and retry the release. The artifacts of run 590 expire after 90 days (expires_at 2027-03-26). From memory, GitHub allows a rerun only within 30 days of the original run; web lookup was denied in this session, so that limit is not confirmed. If it holds, an expired artifact can never be recovered by a rerun. Trigger (constructed): releasing or break-glass republishing a commit more than 90 days old, which no org release was shown to do. Impact: the documented recovery would not work. Fix if the text is touched: say to rerun push CI for a missing artifact, and to release from a new version bump once the artifact has expired. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full diff against the task, the goal restatement, and T13 / RR-tooling-04 from task 058, with call sites, real CI and release logs, and the documentation. The restatement matches the task.

Run selection is correct: it filters on head_sha, the push event and success, an empty result yields null fields that the guard rejects, and the artifact name uses run_number while the download uses the run id. The checkout is fresh and artifacts/ has no tracked files, so New-Item does not collide. The upload glob flattens to artifacts/packages, which matches the relative-path comparison in PackageSetCheck.

PackageSetCheck compares exact filenames and the nuspec id and version, and both callers set exit code 1 on failure. The removed helpers in pack-command.cs have no remaining callers, and the Regex global using is still needed by nupkg-readme-check.cs. The key reaches only the push step, and OIDC login now follows validation. Probe mode still skips every step except login and its result message. check-version stays non-strict, as before.

The defect is the symbol package: CI does not upload it, the old release path pushed it, and the new check does not notice it is missing (M1). agent.md still describes the old release pipeline (M2). The recovery text for an expired artifact is a constructed nit (M3).

The recorded Results cover build, pack, smoke, four negative cases, a mocked download and the audit. They do not mention the missing .snupkg. No targeted command was needed beyond read-only inspection.
