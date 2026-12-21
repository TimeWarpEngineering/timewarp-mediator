# Work — task 055

## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator (filter `TimeWarp*`).

- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only. Bump them.
- Do not change `<Version>` in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053); hand-fix those.
- Edit Directory.Packages.props in this repo only.
