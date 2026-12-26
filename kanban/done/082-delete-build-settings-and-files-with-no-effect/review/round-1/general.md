# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e47519a99f00ca8bdb44b3c2b2be01127d7145e8..b81417d8219179934a94fd28b0cfa512d3732ad8
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: .gitignore:1

Violation. The rewrite removed the first line `# Modified by Steven T. Cramer`. Trigger (produced): this diff. .gitignore came from MediatR (first commit 458aca32), and commit 4c49c5b9 added the line as fork attribution. agent.md, under Code Style, says files carried over from MediatR keep that first line as the Apache-2.0 section 4(b) change notice, 'so do not remove it'. The file still holds original entries such as [Bb]in/, [Oo]bj/, *.suo, *.user and *.log. Impact: a stated repository rule is broken and the change notice is lost; build behavior is not affected. Fix: put `# Modified by Steven T. Cramer` back as line 1 of .gitignore. Recurrence: an audit check could require the line in the files that carry it; none was found (proposed).

### M2 — Severity: suggestion — Status: open

- Location: agent.md:86

Opportunity, documentation drift caused by this change. Trigger (produced): agent.md:86 says `TimeWarp.Nuru` 4.0.0-beta.28 ships lib/net11.0 only, but Directory.Packages.props:25 now pins 4.0.0-beta.31. agent.md:95 lists Source Link among the things the root Directory.Build.props sets, but this change deleted the package reference there; the SDK now supplies the provider and source/Directory.Build.props holds the Source Link settings. Impact: agents read this file every session and would look for, or restore, a setting that was removed on purpose. Fix: drop the version number at line 86 (beta.31 also ships only lib/net11.0), and remove Source Link from the root list at line 95, or say that the SDK provides it and source/Directory.Build.props configures it. Recurrence: leaving the version number out of the prose keeps the next pin bump from making it stale.

### M3 — Severity: suggestion — Status: open

- Location: kanban/in-progress/082-delete-build-settings-and-files-with-no-effect/work.md:23

Opportunity. The recorded Results do not cover the whole change. Trigger (produced): the diff bumps TimeWarp.Build.Tasks to 2.0.1-beta.5, TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.31, and TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.18. ## Results and ### How to validate name none of them and say only that no test files or executable code changed. The bumps themselves are fine and should stay if they came from audit --fix. Impact: a reader cannot tell that the dev CLI CI runs was moved to new dependencies, or that it was rebuilt on them. The bin/dev binary on disk does contain the beta.31 and beta.18 version strings, so a rebuild happened but was not recorded. Fix: add to ## Results the five bumps and their source, and state that the dev CLI was rebuilt with the new pins and which recorded commands ran on that build. Recurrence: none proposed; this is a judgment about the record.

## Reviewer notes

Reviewed the full diff from master to b81417d8, the task, the restatement, the recorded Results, and RR-tooling-08 and T26 in task 058. Searched the repository for every removed property, the Source Link package, CS1701/CS1702 and the deleted collaboration folder: no live consumer remains. RepositoryRoot is kept and source/Directory.Build.props still uses it for the logo, notice and unlicense. Read the SDK 11.0.101 files, which the task said to check first: Microsoft.NET.Sdk.props:44 defaults Deterministic to true, Microsoft.CSharp.Core.targets:74 appends 1701 and 1702 to NoWarn, and Microsoft.NET.Sdk.SourceLink.props and .targets import the GitHub provider unless a Source Link package is referenced. The suppression baseline correctly drops the two removed codes. The nuspecs of both packages on disk and the three Source Link JSON files all name commit 35055a69; the earlier pack is gone, so the comparison itself rests on the record. In .gitignore, no tracked file is newly ignored and build output is still ignored. The pack-command.cs edit changes only the Design comment and matches the removed property. The product change is correct. Three open findings remain: the removed change notice (M1), stale agent.md text (M2), and package bumps missing from Results (M3).
