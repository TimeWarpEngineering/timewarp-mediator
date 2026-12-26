## Goal (implementer restatement)

Find out what the dev CLI's hidden trim and AOT warnings say

- Remove IL2026 and IL3050 from `NoWarn` in `tools/dev-cli/Directory.Build.props`, run `self-install`, and record what is reported.
- Fix what is real. For anything still hidden, give the reason in the comment. The current comment says the codes do not apply, and they do.
- Eight of the nine org repositories checked hide these two codes, so the result belongs in the fleet template too.

## Session

Reviewed T27, the owner decision and RR-tooling-11 from task 058. The CLI still enables PublishAot and suppresses both diagnostics.

The beta.28 DevCli self-install handler captures publish output and prints it only on failure. The installer reported “Publishing dev CLI...” and a successful installation. A direct publish with native code generation also emitted no diagnostics on SDK 11.0.101. No call site needed a fix. IL2104 and IL3053 remain suppressed as per-assembly summaries, so this check makes no claim about all dependency internals.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-26T02:09:34Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:13:24Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 63dcf960-d680-4e27-bda5-9635ffefe02a, max-turns 80, artifacts verdict.json — 2026-12-26T02:16:12Z

### Fleet template

TimeWarpEngineering/timewarp-ganda#936 tracks removing IL2026 and IL3050 from the shared dev CLI template and verifying a freshly scaffolded CLI.

## Results

The Mediator dev CLI now reports trim and Native AOT diagnostics at individual calls. Removing IL2026 and IL3050 from the CLI settings and suppression baseline exposed no warnings during native publication.

### How to validate

- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev --version`. Both passed.
- Expect — The native CLI installs and prints its version. Confirm compiler output with `dotnet publish tools/dev-cli/dev.cs -o /tmp/mediator083-publish --force -p:NoCache=true`. Passed with native generation and no IL2026 or IL3050.
- `./bin/dev build` passed with zero warnings and zero errors.
- No test files changed or cover these CLI build properties. The native publish and version check exercise them directly.
- `ganda repo audit --fix` passed 45 checks with zero failures and one informational notice about the live task 082 walk.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit 509b529a. Files are under `review/round-1/`.
- Final counts: 0 open, 0 fixed, 1 wontfix (nit M1).
- Disposition: accepted-exceptions. M1 says IL2104 and IL3053 hide nothing today and could be removed too. The reviewer published the CLI with both codes visible and with full dependency detail, and saw no IL warning. They stay because the resume note asks for no other edits here and timewarp-ganda task 936 keeps them hidden in the template. That task should weigh this result.

## Review

- Round 1: Done
