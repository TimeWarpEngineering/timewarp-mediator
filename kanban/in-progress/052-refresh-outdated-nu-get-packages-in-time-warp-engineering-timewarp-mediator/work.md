# Work — task 052

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-mediator (filter `TimeWarp.Nuru*`).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change `<Version>` in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
