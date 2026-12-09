# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 049 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

Roll these ten pins into the same change. `ganda nuget outdated` on 2026-12-09 named each one. Set them in `Directory.Packages.props`. TimeWarp packages stay on the prerelease line in this table. Bump `TimeWarp.SourceGenerators` before removing the three opt-out lines, so the TWA0023, TWA0053 and TWA0054 fixes are made under 1.0.0-beta.22. Fix any further findings that package reports, and record them in `## Results`. The only `severity = none` lines this task removes are the three that name task 050.

After the `TimeWarp.Nuru`, `TimeWarp.Nuru.DevCli` and `TimeWarp.Terminal` bumps, rebuild `./bin/dev` with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Where `agent.md` states one of these package versions, update it to the pin this task lands.

If nuget.org has a newer version on the same line when the walk runs, take that version and record it in `## Results`.

| Package | Pin |
|---------|-----|
| Microsoft.Extensions.DependencyInjection | 11.0.1 |
| Microsoft.Extensions.Logging | 11.0.1 |
| Microsoft.NET.Test.Sdk | 18.13.0 |
| Microsoft.SourceLink.GitHub | 11.0.101 |
| TimeWarp.Build.Tasks | 2.0.1-beta.3 |
| TimeWarp.Nuru | 4.0.0-beta.21 |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.21 |
| TimeWarp.SourceGenerators | 1.0.0-beta.22 |
| TimeWarp.Terminal | 2.0.0-beta.7 |
| xunit.runner.visualstudio | 4.0.2 |

## Depends on

- 049

## Checklist

- [ ] `Directory.Packages.props` pins the ten packages at the versions in the description
- [ ] `./bin/dev` is rebuilt after the dev CLI package bumps
- [ ] `agent.md` names the package versions this task lands
- [ ] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [ ] The TWA0023, TWA0053 and TWA0054 entries under `.editorconfig` are gone from `.timewarp/suppression-baseline.json`
- [ ] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [ ] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [ ] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Notes: 01a258e1-d627-7613-bcde-ad5c33b8dabe (2026-12-09), Steven asked to roll the outdated package pins into this task before launch
