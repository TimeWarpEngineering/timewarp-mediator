## Goal (implementer restatement)

- Delete the copied trace context reader once Nuru reads TRACEPARENT.
- Update TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.31 as part of this task.
- Delete `incoming-trace-context.cs`, its call in `dev.cs`, and the last paragraph of `telemetry.md`.

## Session

2026-12-26 — Task 084 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:15:40Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 820eeb09-7806-4917-8b4a-eca65410fc3f, max-turns 80, artifacts verdict.json — 2026-12-26T02:17:14Z

## Review

- Round 1: Done

## Notes

Checked task 058 recommendation T28, its decision and RR-tooling-05 against the current CLI. The local reader still used UnsafeAccessor to replace the activity span ID.

NuGet rejected Amuru beta.17 with NU1605 because Nuru beta.31 requires beta.18. Updated the direct Amuru pin to that minimum.

## Results

The dev CLI now uses TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 for incoming trace context. Removed the copied reader, its startup call and the obsolete telemetry paragraph. The CLI no longer writes a private .NET activity field.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after the Amuru update.
- `./bin/dev build` passed with zero warnings and zero errors.
- No test files reference `IncomingTraceContext` or `TRACEPARENT`.
- Smoke — Run `./bin/dev benchmark list --json` against a local OTLP HTTP/protobuf collector with `TRACEPARENT=00-1234567890abcdef1234567890abcdef-abcd1234ef567890-01`, then with `TRACEPARENT=invalid`.
- Expect — Both commands succeed. The first exported command span has the supplied trace ID and parent span ID. The second starts a new trace without a parent. Both cases passed.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, commit 2b291eedd878a8820f18d268085d3f48afe8f1ca.
- Findings: 0 bugs, 0 suggestions, 0 nits. Disposition: `clean`.
- The review read the diff and the record above. It did not rerun the build, tests or audit.
- Review files: `review/review-framework.md` and `review/round-1/`.
