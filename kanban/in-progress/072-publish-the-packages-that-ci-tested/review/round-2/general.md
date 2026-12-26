# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: dd592dfade8e1559a84b84f069a4b9150b4f0f82..7ea24cf050b2397c71407a13795d520ef36f3821
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: .github/workflows/workflow.yml:114

Violation. The release stopped publishing the TimeWarp.Mediator symbol package because the CI artifact held only *.nupkg. Fixed in 1a7d88ac: the Upload Artifacts step also uploads artifacts/packages/*.snupkg, RepoLayout.Package records IncludeSymbols (TimeWarp.Mediator true, Generators false, matching the project files), and PackageSetCheck requires exactly the declared .nupkg and .snupkg files and checks the id and version in each manifest. Pack and release both use that check. The push of *.nupkg stays, and NuGet sends the sibling .snupkg from the same folder.

### M2 — Severity: suggestion — Status: fixed

- Location: agent.md:26

Opportunity (documentation drift). The dev workflow row still described the old clean, build, pack and push release. Fixed in 1a7d88ac: the row now says release mode validates the package set in artifacts/packages and runs check-version, and that GitHub Actions does the download and the push. The dev pack row also names the Mediator snupkg.

### M3 — Severity: nit — Status: fixed

- Location: documentation/overview.md:83

Violation, constructed. The recovery text told the reader to rerun push CI for an expired artifact, which may not be possible that late. It was wontfix in round 1 as a constructed trigger. Fixed anyway in 1a7d88ac: a missing artifact calls for a rerun of push CI, and an expired one calls for a version bump and a release from the new push run.

## Reviewer notes

Reviewed the delta since round 1 (1a7d88ac plus the kanban landing commit) against M1, M2, M3, the goal restatement and the task. The restatement still matches the task, so there is no misread to record.

Symbols: both upload patterns share the folder artifacts/packages, so the artifact should stay flat, which is what the relative-path comparison in PackageSetCheck needs. The IncludeSymbols values agree with source/Directory.Build.props and the override in the Generators project. Pack deletes the output folder first, so a stale .snupkg cannot fail the exact-set check. The three local packages have the expected names, and each holds one nuspec with the right id and version, the .snupkg included.

Callers: RepoLayout.Packages is read only by pack-command.cs and package-set-check.cs, and both work with the new record member. The key is still scoped to the push step, and OIDC login still follows validation.

Documentation: agent.md and documentation/overview.md agree with the code. The Design region of pack-command.cs mentions only nupkgs. That is still true, though it does not mention the symbol package, so I did not raise it.

Record: the Round 1 fixes section of Results covers build, pack with package smoke, release mode, three negative cases for the symbol and manifest checks, and the audit. No live download or push has been run, and Results says so. I ran no gate and needed no targeted command beyond read-only inspection.
