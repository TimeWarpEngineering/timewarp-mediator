## Goal (implementer restatement)

Publish the packages that CI tested.

- In release mode, download the `Packages-*` artifact of the green push run, check the package set and the version, and push. Remove clean, build, and pack from release mode.
- Give the publishing key only to the push step. Update `documentation/overview.md:79-80`.

## Session

Reviewed T13, its filing decision and RR-tooling-04 against the current workflow and CLI. The guard counts successful runs and the release handler rebuilds with the key in scope.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:43:00Z

## Results

The release job downloads the exact Packages artifact from the successful push run for the tagged commit. Pack and release share a check of filenames and embedded NuGet identities against the package record and source version. Release runs check-version before OIDC login and gives the key only to the push step. The release guide describes artifact promotion and recovery when the artifact expires.

### How to validate

- Smoke — Run `./bin/dev pack --no-build` after the build, then `./bin/dev workflow --mode release` with the two resulting packages. Repeat with an extra or missing package, a renamed sibling, and an incorrect embedded version.
- Expect — Valid packages pass unchanged when the version is new. Each invalid set exits 1 before check-version. Only the Actions push step publishes.
- `./bin/dev build` passed with zero warnings and errors.
- No standalone tests reference WorkflowCommand, PackCommand or PackageSetCheck. `./bin/dev pack --no-build` passed layout checks and the net11.0 package smoke printed package-pong.
- `./bin/dev workflow --mode release` passed for 15.0.0-beta.14 with both SHA-256 hashes unchanged. All four negative cases failed as expected.
- Parsed workflow YAML and exercised the PowerShell download with a mocked gh response. Run 12345678901 selected Packages-42 for run number 42. No live release or push to NuGet was performed.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.
