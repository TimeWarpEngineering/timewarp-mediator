# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e47519a99f00ca8bdb44b3c2b2be01127d7145e8..b81417d8219179934a94fd28b0cfa512d3732ad8
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: .gitignore:1

Violation. The rewrite removed the first line `# Modified by Steven T. Cramer`. Trigger (produced): this diff. .gitignore came from MediatR (first commit 458aca32), and commit 4c49c5b9 added the line as fork attribution. agent.md, under Code Style, says files carried over from MediatR keep that first line as the Apache-2.0 section 4(b) change notice, 'so do not remove it'. The file still holds original entries such as [Bb]in/, [Oo]bj/, *.suo, *.user and *.log. Impact: a stated repository rule is broken and the change notice is lost; build behavior is not affected. Fix: put `# Modified by Steven T. Cramer` back as line 1 of .gitignore. Recurrence: an audit check could require the line in the files that carry it; none was found (proposed).

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: agent.md:86

Opportunity, documentation drift caused by this change. Trigger (produced): agent.md:86 says `TimeWarp.Nuru` 4.0.0-beta.28 ships lib/net11.0 only, but Directory.Packages.props:25 now pins 4.0.0-beta.31. agent.md:95 lists Source Link among the things the root Directory.Build.props sets, but this change deleted the package reference there; the SDK now supplies the provider and source/Directory.Build.props holds the Source Link settings. Impact: agents read this file every session and would look for, or restore, a setting that was removed on purpose. Fix: drop the version number at line 86 (beta.31 also ships only lib/net11.0), and remove Source Link from the root list at line 95, or say that the SDK provides it and source/Directory.Build.props configures it. Recurrence: leaving the version number out of the prose keeps the next pin bump from making it stale.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/082-delete-build-settings-and-files-with-no-effect/work.md:23

Opportunity. The recorded Results do not cover the whole change. Trigger (produced): the diff bumps TimeWarp.Build.Tasks to 2.0.1-beta.5, TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.31, and TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.18. ## Results and ### How to validate name none of them and say only that no test files or executable code changed. The bumps themselves are fine and should stay if they came from audit --fix. Impact: a reader cannot tell that the dev CLI CI runs was moved to new dependencies, or that it was rebuilt on them. The bin/dev binary on disk does contain the beta.31 and beta.18 version strings, so a rebuild happened but was not recorded. Fix: add to ## Results the five bumps and their source, and state that the dev CLI was rebuilt with the new pins and which recorded commands ran on that build. Recurrence: none proposed; this is a judgment about the record.

## Reviewer summary

I reviewed task 082 at b81417d8 against the original task, the implementer restatement, and RR-tooling-08 in task 058. The restatement matches the task, so there is no misread to record.

The deletions are sound:
- Nothing outside kanban still reads the nine removed properties in msbuild/repository.props.
- SDK 11.0.101 sets Deterministic, adds 1701 and 1702 to NoWarn, and imports the GitHub Source Link provider.
- The packages left in artifacts/packages carry repository commit 35055a69. The Source Link JSON for all three source projects maps to that same commit.
- The "before" pack is no longer on disk, so the before/after match rests on the recorded Results.
- No tracked file is newly ignored, and no build output became untracked in this worktree.

Three findings are open, all small:
- M1: .gitignore lost its "Modified by Steven T. Cramer" first line, which agent.md says not to remove.
- M2: agent.md still names the Nuru beta.28 pin and says the root Directory.Build.props holds Source Link.
- M3: ## Results leaves out five package bumps, four of which are dev CLI pins.

I did not run a build, test, pack, audit, or hook; I only read files and used read-only git. Master is 20 commits ahead, and a trial merge reported no conflicts. I edited no product or kitchen files, and the review disposition still has to go into ## Results after the fix pass.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
