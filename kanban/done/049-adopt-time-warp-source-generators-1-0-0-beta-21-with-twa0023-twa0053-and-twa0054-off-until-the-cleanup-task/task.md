# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 050 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 050 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 050 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 050 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 050 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 050.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Move the `TimeWarp.SourceGenerators` pin from 1.0.0-beta.17 to 1.0.0-beta.21 (the latest on
nuget.org) so `package-pin-currency` stops failing. beta.21 turns TWA0023, TWA0053 and TWA0054
on by default, so `.editorconfig` switches those three off, one line each, each naming task 050
as the task that removes it. No source fixes for those rules here.

Acceptance:

- `Directory.Packages.props` pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21
- `.editorconfig` has exactly one `none` line per rule (TWA0023, TWA0053, TWA0054), each naming task 050, and no older line for those rules
- `./bin/dev build` passes with no source edits; tests pass
- `ganda repo audit` is green on `package-pin-currency` (host audit step checks this)

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 050
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session de23e031-a854-4dc6-9020-8fe2edc05284, max-turns 500, Done — 2026-12-06T22:51:11Z
- Review oracle: grok session 987cbea4-cef4-4c69-b20e-7db68d49b9cc (2026-12-07), effort 1, roster general
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 987cbea4-cef4-4c69-b20e-7db68d49b9cc, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-06T22:58:11Z

## Review

- Round 1: Done
## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.

## Results

`TimeWarp.SourceGenerators` moves from 1.0.0-beta.17 to 1.0.0-beta.21 in `Directory.Packages.props`,
the latest version on nuget.org. That clears the `package-pin-currency` audit failure that blocked
every branch here. beta.21 turns TWA0023 (type-stem identifiers), TWA0053 (comments outside
context regions) and TWA0054 (dated text in regions) on by default. The `[*.cs]` section of
`.editorconfig` now sets each of the three to `none`, one line per rule, and each line names
task 050, the cleanup task that fixes the findings and removes the lines. No earlier
`.editorconfig` line set these rules. No source file changes.

The host audit's `analyzer-suppressions` check then failed on those three `.editorconfig` lines.
`.timewarp/suppression-baseline.json` now lists TWA0023, TWA0053 and TWA0054 under `.editorconfig`,
added by hand. That follows the timewarp-nuru route this task names (nuru commit 3643b85f, task 609,
did the same). Task 050 removes the three `.editorconfig` lines and these three baseline entries
together.

Gates:

- `./bin/dev build --clean`: passed, 0 warnings, 0 errors. `source/timewarp-mediator/obj/project.assets.json` resolves `TimeWarp.SourceGenerators/1.0.0-beta.21`
- Tests: no test file changed and no production code changed. This dev CLI's `test` command takes no file arguments, and the test projects are `dotnet test` projects, not Jaribu runfiles. As a check that the analyzer loads in a project that still references it: `dotnet test tests/timewarp-mediator-generators-tests/timewarp-mediator-generators-tests.csproj -c Release` passed, 53/53. CI runs the full suite
- `./bin/dev deps check`: not run. This dev CLI has no `deps` command
- `ganda repo audit`: left to the host audit step
- Audit fix pass (`analyzer-suppressions`): changed only `.timewarp/suppression-baseline.json`, no code and no build input, so no gate was rerun

### How to validate

Smoke: `./bin/dev build --clean`, then `grep TimeWarp.SourceGenerators Directory.Packages.props` and `grep TWA00 .editorconfig`.

Expect: the build succeeds with 0 warnings and 0 errors. The pin reads `1.0.0-beta.21`. `.editorconfig` has three `severity = none` lines, one each for TWA0023, TWA0053 and TWA0054, and each names task 050. `ganda repo audit` reports `package-pin-currency` green.

### Review

Round 1, effort 1, reviewer `general`. Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0/0/0, nit 0/0/0. Final open count 0. Disposition: clean. No wontfix and no escalation. The implementer restatement matches the original task, so there is no misread under Learnings.

Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

