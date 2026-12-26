## Goal (implementer restatement)

Keep one record per package in the dev CLI.

- Replace the package lists with one record per package, with an empty `lib/` list for Generators. Delete the `checkVersionConfig.packages` override.
- Keep the missing-package branch at `pack-command.cs:133-138`.
- **Done when:** `dev pack` fails if the Generators package has a `lib/` folder.

## Session

- Task 063 is done. Checked task 058 recommendations, decisions and disposition for T12. Both challenges used the same model, so I checked RR-tooling-06 against the current files. All four lists remain and the versionless filename case still needs the missing-package branch.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T01:17:41Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0928b22b-9f21-4966-85db-3a1c1143e372, max-turns 80, artifacts verdict.json — 2026-12-26T01:18:58Z

## Results

Each dev CLI package record now supplies its project, ID, required entries and exact lib/ frameworks. Pack rejects any lib/ content in Generators and retains the missing-package diagnostic. The consumer smoke test uses the distinct declared frameworks. Check-version discovers both packages through MSBuild.

### Review disposition

Clean. One round at effort 1 (general) reviewed 33748fd5. It raised 0 findings: 0 bugs, 0 suggestions, 0 nits. The host writes the round under `review/round-1/`.

### How to validate

- `./bin/dev build` passed with zero warnings and errors.
- No test files changed or reference RepoLayout or PackCommand. The consumer smoke project runs through pack.
- Smoke with Generators IncludeBuildOutput temporarily set to true. Expect `./bin/dev pack --no-build` to reject the added lib/net11.0 folder. It exited 1 with `lib/ folders are [net11.0], expected []`.
- Smoke after restoring the project with `./bin/dev pack --no-build`. Expect both layouts to pass and the consumer to print package-pong. Passed on net11.0.
- `./bin/dev check-version` passed. MSBuild evaluated three projects and selected TimeWarp.Mediator and TimeWarp.Mediator.Generators.
- `ganda repo audit --fix` passed 45 checks with zero failures and one informational warning about the live task 065 walk.

## Review

- Round 1: Done
