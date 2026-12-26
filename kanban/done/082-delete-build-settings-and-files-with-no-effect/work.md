## Goal (implementer restatement)

Delete build settings and files with no effect
- Delete the unread properties in `msbuild/repository.props`, `.agents/collaboration/readme.md`, and the unused `.gitignore` entries. Keep `RepositoryRoot` and the entries the audit requires.
- Delete `Deterministic`, the CS1701 and CS1702 entries in `NoWarn`, and the Source Link package.
- **Done when:** a pack from before and one from after carry the same repository commit and source mapping.
- **Check first:** the second challenge ran on the same model as the first for RR-tooling-08. The second bullet rests on SDK files that `disposition.md` read, and was not challenged.

## Session

- Implementation on 2026-12-26 in the task 082 claim. Checked task 058 T26 and RR-tooling-08 against snapshot 202c76e8.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T02:05:34Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 451ee767-8715-4b9c-a9b1-efb3c68a8208, max-turns 120, artifacts verdict.json — 2026-12-26T02:07:44Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T02:09:39Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T02:17:46Z
- Conflict: ci found origin/master (a1f05b2f9) conflicting in Directory.Packages.props; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T02:14:21Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
- Round 3: Done
## Notes

SDK 11.0.101 sets Deterministic in Microsoft.NET.Sdk.props, adds 1701 and 1702 in Roslyn/Microsoft.CSharp.Core.targets and imports the GitHub provider in Microsoft.NET.Sdk.SourceLink.props and .targets. RepositoryRoot still locates package assets. Only the deleted PackagesDirectory used ArtifactsDirectory.

## Results

Removed nine unused path and name properties, the collaboration placeholder and legacy ignore patterns. The build now relies on SDK defaults for deterministic output, two compiler warning exclusions and GitHub Source Link. Both packs retained the same repository metadata and source mapping.

Round 1 fixes restored the MediatR change notice on line 1 of `.gitignore` (M1) and corrected the Nuru and Source Link guidance in `agent.md` (M2). The implementation audit (`ganda repo audit --fix`) updated `TimeWarp.Build.Tasks` from 2.0.1-beta.4 to 2.0.1-beta.5, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` from 4.0.0-beta.28 to 4.0.0-beta.31, and `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` from 3.0.0-beta.17 to 3.0.0-beta.18 (M3). The initial build preceded those updates. The final pack and the fix pass build used the dev CLI rebuilt with the new pins.

Review disposition: `clean` after 3 rounds. The roster was `general`, at effort 2 in round 1 and effort 1 in rounds 2 and 3. Round 3 covered the merge of origin/master and raised nothing new. Final counts: 1 bug fixed (M1), 2 suggestions fixed (M2, M3), 0 open, 0 wontfix. The record is in `review/review-framework.md`, `review/round-1/`, `review/round-2/` and `review/round-3/`.

### How to validate

- Smoke — Run `./bin/dev pack` before and after applying the product diff at the same HEAD. Save the first artifacts/packages directory and source projects' Release Source Link JSON before repacking.
- Expect — Both package layouts pass and the smoke consumer returns package-pong. Compare the nuspec repository attributes and verify the same Source Link JSON in both symbols packages' portable PDBs.
- `./bin/dev build` passed with zero warnings and errors in both the initial implementation and the fix pass. No test files changed or were named in the findings.
- `./bin/dev pack` passed before and after. Both nupkgs and the snupkg retained commit 35055a69e95bb53cd5f87f50cc3b286212fc8ea6. All three source projects' maps matched byte for byte and both packaged PDBs contained the same library map.
- `ganda repo audit --fix` passed 45 checks with zero failures and one informational notice about the separate task 070 walk. The audited tree also passed the pack and metadata comparison. The fix pass audit passed all 46 checks with zero warnings.

### CI conflict fix

Merged origin/master at 5b24bcda into the task branch. The only difference from master in Directory.Packages.props is removal of Microsoft.SourceLink.GitHub. No standalone test covers this file and the finding named none.

- `./bin/dev build` passed with zero warnings and errors after rebuilding the CLI.
- `./bin/dev pack` verified both package layouts and the net11.0 smoke consumer returned package-pong.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.
