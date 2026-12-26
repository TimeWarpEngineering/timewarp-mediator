## Goal (implementer restatement)

Publish the packages that CI tested.

- In release mode, download the `Packages-*` artifact of the green push run, check the package set and the version, and push. Remove clean, build, and pack from release mode.
- Give the publishing key only to the push step. Update `documentation/overview.md:79-80`.

## Session

Reviewed T13, its filing decision and RR-tooling-04 against the current workflow and CLI. The guard counts successful runs and the release handler rebuilds with the key in scope.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:43:00Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 72efc2c3-27a2-461f-a13c-449d13f04afb, max-turns 120, artifacts verdict.json — 2026-12-26T01:45:24Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T01:50:12Z

## Results

The release job downloads the exact Packages artifact from the successful push run for the tagged commit. The artifact includes both NuGet packages and the Mediator symbol package. Pack and release share a check of filenames and embedded NuGet identities against the package record and source version. Release runs check-version before OIDC login and gives the key only to the push step. The release guide describes artifact promotion and recovery when the artifact expires.

### How to validate

- Smoke — Run `./bin/dev pack --no-build` after the build, then `./bin/dev workflow --mode release` with both packages and the Mediator symbol package. Repeat with an extra or missing package, a renamed sibling, and an incorrect embedded version.
- Expect — Valid packages pass unchanged when the version is new. Each invalid set exits 1 before check-version. Only the Actions push step publishes.
- `./bin/dev build` passed with zero warnings and errors.
- No standalone tests reference WorkflowCommand, PackCommand or PackageSetCheck. `./bin/dev pack --no-build` passed layout checks and the net11.0 package smoke printed package-pong.
- `./bin/dev workflow --mode release` passed for 15.0.0-beta.14 with both SHA-256 hashes unchanged. All four negative cases failed as expected.
- Parsed workflow YAML and exercised the PowerShell download with a mocked gh response. Run 12345678901 selected Packages-42 for run number 42. No live release or push to NuGet was performed.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Round 1 fixes

- M1. CI uploads the sibling symbol package. Pack and release require exactly the files declared by RepoLayout and check all three manifests.
- M2. Updated the agent command table to describe release validation and the Actions download and push. Clarified recovery for expired artifacts in the release guide (M3).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded. `./bin/dev build` passed with zero warnings and errors. No standalone tests cover RepoLayout or PackageSetCheck.
- `./bin/dev pack --no-build` passed with package-pong. The parsed workflow upload patterns selected all three files.
- `./bin/dev workflow --mode release` passed for 15.0.0-beta.14. Removing the Mediator symbols, adding Generators symbols and substituting the Generators manifest each exited 1 before check-version. Restored the original files. No live publish.
- `ganda repo audit --fix` passed with 45 checks passing, zero failures and one informational warning about the active task 070 walk.

### Review

- Disposition: `clean` after 2 rounds (effort 2, roster: general). Round 1 reviewed dd592dfa, round 2 reviewed 7ea24cf0.
- Final counts: bug 1 fixed, suggestion 1 fixed, nit 1 fixed, 0 open, 0 wontfix.
- M1 (bug, fixed in 1a7d88ac): the CI artifact now includes `TimeWarp.Mediator.<version>.snupkg`, and pack and release fail when it is missing.
- M2 (suggestion, fixed in 1a7d88ac): the `dev workflow` row in `agent.md` describes the new release mode.
- M3 (nit, wontfix in round 1, fixed in 1a7d88ac): an expired artifact now calls for a version bump, not a rerun.
- The download and push steps have not run live. The next release is their first real run.
- Files: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
