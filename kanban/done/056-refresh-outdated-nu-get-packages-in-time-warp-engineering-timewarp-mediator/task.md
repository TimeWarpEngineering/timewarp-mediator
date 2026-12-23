# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator.
Filter: (all)
Outdated:
  Microsoft.CodeAnalysis.Analyzers 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on source/timewarp-mediator-analyzers/timewarp-mediator-analyzers.csproj)
  Microsoft.CodeAnalysis.CSharp 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on samples/timewarp-mediator-examples-generated-requests-generator/timewarp-mediator-examples-generated-requests-generator.csproj)
  Microsoft.CodeAnalysis.CSharp.Workspaces 5.12.0 -> 5.13.0 (dev-only: tests/timewarp-mediator-analyzers-tests/timewarp-mediator-analyzers-tests.csproj)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Session

- Minted by ganda task wave run 20261223T000515Z-1aec6b
- Wave plan: dev-only, no release

## Resume note

2026-12-23

```text
Task 057 merged in PR #155 with sdk-roslyn ceilings for the four explicitly named pins. Merge current origin/master into the existing 056 branch. Restore the incompatible 5.13.0 updates from commit 51662ad6 to the current compatible values (5.12.0) in Directory.Packages.props, preserving all task history and any compatible updates. Run the ceiling-aware outdated selector against the original scope and compatible build/test gates, including the existing compiler compatibility assertion. If no compatible refresh remains, document the outcome and use supported board-only closure on task 056. Preserve applicable audit fixes. No discretionary version bump or release.
```
