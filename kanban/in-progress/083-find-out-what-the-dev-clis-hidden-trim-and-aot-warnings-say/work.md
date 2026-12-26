## Goal (implementer restatement)

Find out what the dev CLI's hidden trim and AOT warnings say

- Remove IL2026 and IL3050 from `NoWarn` in `tools/dev-cli/Directory.Build.props`, run `self-install`, and record what is reported.
- Fix what is real. For anything still hidden, give the reason in the comment. The current comment says the codes do not apply, and they do.
- Eight of the nine org repositories checked hide these two codes, so the result belongs in the fleet template too.

## Session

Reviewed T27, the owner decision and RR-tooling-11 from task 058. The CLI still enables PublishAot and suppresses both diagnostics.

The beta.28 DevCli self-install handler captures publish output and prints it only on failure. The installer reported “Publishing dev CLI...” and a successful installation. A direct publish with native code generation also emitted no diagnostics on SDK 11.0.101. No call site needed a fix. IL2104 and IL3053 remain suppressed as per-assembly summaries, so this check makes no claim about all dependency internals.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-26T02:09:34Z

### Fleet template

The [Ganda template](https://github.com/TimeWarpEngineering/timewarp-ganda/blob/master/source/timewarp-ganda/templates/dev-cli/directory.build.props.template) still hides both codes. In a timewarp-ganda claim, remove IL2026 and IL3050 from the template, retain the RCS1194 explanation, explain IL2104 and IL3053 as dependency summaries and publish a freshly scaffolded CLI to check its own calls. This Mediator claim cannot change the shared template.

## Results

The Mediator dev CLI now reports trim and Native AOT diagnostics at individual calls. Removing IL2026 and IL3050 from the CLI settings and suppression baseline exposed no warnings during native publication.

### How to validate

- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev --version`. Both passed.
- Expect — The native CLI installs and prints its version. Confirm compiler output with `dotnet publish tools/dev-cli/dev.cs -o /tmp/mediator083-publish --force -p:NoCache=true`. Passed with native generation and no IL2026 or IL3050.
- `./bin/dev build` passed with zero warnings and zero errors.
- No test files changed or cover these CLI build properties. The native publish and version check exercise them directly.
- `ganda repo audit --fix` passed 45 checks with zero failures and one informational notice about the live task 082 walk.

## Blocked

2026-12-26: Update source/timewarp-ganda/templates/dev-cli/directory.build.props.template in a separate timewarp-ganda claim to complete the fleet-template checklist item.
