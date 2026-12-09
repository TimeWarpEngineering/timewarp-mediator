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

## Goal (implementer restatement)

Bump the ten package pins in `Directory.Packages.props` (SourceGenerators to 1.0.0-beta.22 first),
rebuild `./bin/dev`, and update the versions `agent.md` names. Then delete the three
`.editorconfig` lines that switch TWA0023, TWA0053 and TWA0054 off (and their baseline entries)
and fix every finding those rules and beta.22 report, so the build is clean at default severity.
Decide whether the shipped `TimeWarp.Mediator` project keeps CS1591 (XML docs on every public
member) or silences it like timewarp-architecture and timewarp-terminal, and record the choice.
Acceptance: build clean, no new suppressions, any public API rename listed in `## Results`.

## Depends on

- 049

## Checklist

- [x] `Directory.Packages.props` pins the ten packages at the versions in the description
- [x] `./bin/dev` is rebuilt after the dev CLI package bumps
- [x] `agent.md` names the package versions this task lands
- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The TWA0023, TWA0053 and TWA0054 entries under `.editorconfig` are gone from `.timewarp/suppression-baseline.json`
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] `ganda repo audit` passes

## Results

Bumps the ten pins from the description and removes the TWA0023, TWA0053 and TWA0054 opt-out, so the repo now builds clean with those rules at their default severity under TimeWarp.SourceGenerators 1.0.0-beta.22. The pins are Microsoft.Extensions.DependencyInjection 11.0.1, Microsoft.Extensions.Logging 11.0.1, Microsoft.NET.Test.Sdk 18.13.0, Microsoft.SourceLink.GitHub 11.0.101, TimeWarp.Build.Tasks 2.0.1-beta.3, TimeWarp.Nuru 4.0.0-beta.21, TimeWarp.Nuru.DevCli 4.0.0-beta.21, TimeWarp.SourceGenerators 1.0.0-beta.22, TimeWarp.Terminal 2.0.0-beta.7 and xunit.runner.visualstudio 4.0.2. `ganda nuget outdated` on 2026-12-09 showed no newer version on any of those lines. `./bin/dev` is rebuilt with `self-install`, and `agent.md` now names Nuru 4.0.0-beta.21 and Microsoft.Extensions 11.0.1 (`skills/tw-mediator/SKILL.md` gets the same DI pin). Beyond these three rules the package reports TW0007 (file-level `using` outside `global-usings.cs`). Review round 1 fix pass moved those usings into each project's `global-usings.cs` (comparison benchmark, martinothamar-scoped benchmark (new file), generated-requests sample, generators tests, compilation tests). The comparison project now imports only `TimeWarp.Mediator` globally and names the martinothamar and MediatR types fully qualified, because their `IRequest`, `IRequestHandler` and `IMediator` collide. The same pass fixed two TWA0023 locals and one TWA0053 comment in `aot-benchmark-runner.cs`, which only compiles in the `-p:BenchmarkAot=true` lane. A full `--no-incremental` rebuild of the solution now ends with 0 warnings and 0 errors, and so does the AOT benchmark lane. The first pass's zero-warning line was wrong: `./bin/dev build --clean` cleans Debug and builds Release, so the Release projects were not recompiled and their warnings did not print.

- **CS1591 choice:** silenced on the shipped `TimeWarp.Mediator` project too, the same way timewarp-architecture and timewarp-terminal do it. The `NoWarn.Replace('CS1591', '')` override and its `.timewarp/suppression-baseline.json` entry are gone, so the root `Directory.Build.props` CS1591 entry now covers every project. TWA0053 reports XML doc comments, so the `///` docs are removed from `source/timewarp-mediator`. Any why or constraint they carried moved into each file's `#region Design`. Consumers lose the XML IntelliSense text.
- **Apache-2.0 notice:** `// Modified by Steven T. Cramer` stays on the files carried over from MediatR. `.editorconfig` sets `dotnet_diagnostic.TWA0053.allowed_prefixes = <auto-generated, Modified by Steven T. Cramer`. The list is comma-separated because Roslyn's editorconfig parser treats `;` as the start of an inline comment.
- **Public API names (shipped package):** no public type or member name changes. `Unit.Value`, `MediatorBehaviorAttribute.Scope` and the `next` parameter of `IPipelineBehavior.Handle` keep their names. Each carries `[TypeStemIdentifier("reason")]`, the rule's documented opt-out, matched by simple name. It is a new `internal` attribute in `source/timewarp-mediator/type-stem-identifier-attribute.cs`, not a package reference. The `Unit` operator parameters are renamed `first`/`second` -> `leftUnit`/`rightUnit` (operators cannot take named arguments), and the private field `Unit.Instance` is renamed `SingleUnit`.
- **Tests, samples, dev CLI:** about 230 TWA0023 renames, all locals, private fields and test-type members. For example `provider` -> `serviceProvider`, `scope` -> `serviceScope`, `services` -> `serviceCollection`, and dev CLI `Ct` -> `RequestCancellationToken`. TWA0053 comments moved into Design regions or were deleted when they only restated the code. Sample output strings are unchanged.

### How to validate

- `dotnet build timewarp-mediator.slnx -c Release --no-incremental --nologo`: pass, 0 warnings, 0 errors (review round 1 fix pass; was 22 TW0007 warnings before it)
- `dotnet build tests/timewarp-mediator-benchmarks-comparison/timewarp-mediator-benchmarks-comparison.csproj -c Release -p:BenchmarkAot=true --no-incremental -o /tmp/t050-aot`: pass, 0 warnings, 0 errors (was 3 TWA0023 and 2 TWA0053 errors)
- `./bin/dev build`: pass, 0 warnings, 0 errors
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass (first pass). The dev CLI compiles under the new rules.
- `./bin/dev test` takes no file arguments, and these test projects are xunit projects, not Jaribu runfiles, so each edited project ran on its own in sequence. CI runs the full `./bin/dev test`.
  - `dotnet test tests/timewarp-mediator-generators-tests/timewarp-mediator-generators-tests.csproj -c Release --no-build`: pass, 53/53 (rerun in the fix pass)
  - `dotnet test tests/timewarp-mediator-generators-compilation-tests/timewarp-mediator-generators-compilation-tests.csproj -c Release --no-build`: pass, 111/111 (rerun in the fix pass)
  - `dotnet test tests/timewarp-mediator-analyzers-tests/timewarp-mediator-analyzers-tests.csproj -c Release --no-build`: pass, 50/50 (first pass; not touched by the fix pass)
- `./bin/dev verify-samples --no-build`: pass (rerun in the fix pass). Covers the generated-requests sample usings.
- `./bin/dev pack --no-build`: pass (first pass). Both nupkg layouts are verified and the smoke consumer prints `package-pong`. The fix pass changed no packed project.
- `./bin/dev deps check`: not run. This dev CLI has no `deps` command.

Smoke: run `dotnet build timewarp-mediator.slnx -c Release --no-incremental --nologo`. Expect `0 Warning(s)` and `0 Error(s)`, and no `TW0007`, `TWA0023`, `TWA0053` or `TWA0054` anywhere in the output. Run `grep -n "TWA00\(23\|53\|54\).severity" .editorconfig`. Expect no match.

### Review disposition

Two rounds, roster general. Round 1 was effort 3. Round 2 was effort 2 and reviewed the fix delta only. Final counts: 1 bug fixed (M1), 0 open, 0 wontfix. Disposition: clean. Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Implement: 22a220ad-4320-4d77-ae15-e590e8a2abec (2026-12-09), ganda task work implement node
- Notes: 01a258e1-d627-7613-bcde-ad5c33b8dabe (2026-12-09), Steven asked to roll the outdated package pins into this task before launch
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 22a220ad-4320-4d77-ae15-e590e8a2abec, max-turns 500, Done — 2026-12-09T03:54:17Z
- Review: grok session 01a258f0-1316-75d0-84a7-cca4dc078d8e (2026-12-09), round 1, roster general, effort 3, turn cap 200
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a258f0-1316-75d0-84a7-cca4dc078d8e, max-turns 200, artifacts general.md, merged.md — 2026-12-09T04:05:48Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 53e1220e-a64f-420f-8e7e-b1ff6705f2a2, max-turns 500, Done — 2026-12-09T04:10:27Z
- Review: grok session 01a258fe-df0d-7402-8e6a-a71722a107b1 (2026-12-09), round 2, roster general, effort 2, turn cap 120

## Learnings

### Misread

The restatement drops the original's "if nuget.org has a newer version on the same line, take that version" clause and pins the table as written. The work still checked: Results say `ganda nuget outdated` on 2026-12-09 found nothing newer, and the landed pins match the table. The restatement also frames CS1591 as an open choice either way. The original says follow the architecture and terminal silence unless this repo has a reason to keep the docs. The change takes that default and records that consumers lose the XML IntelliSense text.

## Review

- Round 1: Blocked — open M1
- Round 1 fix pass: M1 fixed (TW0007 usings moved to `global-usings.cs`, AOT-lane TWA0023/TWA0053 fixed, warning count re-recorded from a `--no-incremental` build)
- Round 2: Done
