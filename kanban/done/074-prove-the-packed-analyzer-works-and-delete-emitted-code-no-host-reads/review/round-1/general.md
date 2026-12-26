# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c9222d35fad1df0f94457399c2cdb9e79b7e4daa..56a6503f369b0b80678ff8f166b22d8d49b98dfd
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity (documentation drift). The beta.14 release note does not mention the API this change removes. Trigger (produced): a beta.13 consumer upgrades to beta.14. Tag v15.0.0-beta.13 ships the public type GeneratedMediatorAttribute and emits MediatorManifest.Version, Requests and Request(). This branch removes them at version 15.0.0-beta.14, which has no GitHub release yet. Impact: code that uses them stops compiling, and the note for that version does not say why. The edits to 15.0.0.md and 15.0.0-beta.2.md also drop the old names. Fix: add a short paragraph to 15.0.0-beta.14.md. It should say that GeneratedMediatorAttribute, its emitted assembly marker, and the typed MediatorManifest members (Version, Kind*, Requests, Request, RequestEntry) are removed. It should tell readers to use MediatorManifest.Json and to detect the generator with TimeWarpMediatorGenerator and TimeWarpMediatorNamespace. Recurrence: none proposed.

### M2 — Severity: suggestion — Status: open

- Location: agent.md:22

Opportunity (documentation drift). The descriptions of `dev pack` omit the new gate. Trigger (produced): a reader or agent looks up what `dev pack` checks. The agent.md:22 row ends at the consumer that must print `package-pong`, and documentation/overview.md:28-32 says the smoke builds and sends one request. Neither says that a second build must fail with TWM004. Impact: the proof this task adds is recorded only in Design regions, and a TWM004 smoke failure looks unexplained. Fix: add one sentence to each place, for example: a second build sends a scoped request through the unscoped sender and must fail with TWM004, which proves the packed analyzer reports errors. Recurrence: none proposed.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-mediator-generators/manifest-emitter.cs:116

Opportunity. Deleting EmitRequestEntries and CSharpString left two consecutive blank lines at lines 116-117 and again at 167-168. Trigger (produced): the deletions in this diff. These are the only such gaps after a closing brace in source/. Impact: formatting only. Fix: delete one blank line at each place. Recurrence: none proposed.

## Reviewer notes

Scope: the full product diff against the merge base, the task record, the T14 recommendation and its three source findings in task 058, the analyzer and generator code the smoke depends on, and the consumer repos nuru, state, ganda and flow.

Smoke build: the second build uses the same fresh packages folder and version as the first. It defines WRONG_PIPELINE, which scopes both the request and its handler, so the unscoped ISender send is a real wrong-pipeline send. The check needs both a non-zero exit code and the text `error TWM004:`, so an unrelated build failure does not pass. TWM004 is reported only by the analyzer, so the corrected Design region is accurate.

Deletions: the JSON manifest output is unchanged, and no reference to the removed members remains in product code, tests or current documents. The array-cast test was removed because its subject is gone, and its replacement checks a woven behavior in the JSON, so this is not a weakened check. The owner approved deleting the typed members on 2026-12-25.

Detection contract: Nuru's generated-mediator-detector.cs reads exactly the two documented MSBuild properties. Task 071 on origin/master lets TimeWarpMediatorGenerator be set to false, which agrees with this text, and the trial merge has no conflicts.

Recorded gates: build, pack and audit are recorded as passing. The changed xUnit tests are recorded as compiled only, with the run left to CI.

Conclusion: I found no behavior defect. The open items are two documentation gaps and one formatting nit.
