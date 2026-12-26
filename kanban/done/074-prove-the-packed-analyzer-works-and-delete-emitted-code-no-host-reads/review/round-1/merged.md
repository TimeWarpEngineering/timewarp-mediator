# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c9222d35fad1df0f94457399c2cdb9e79b7e4daa..56a6503f369b0b80678ff8f166b22d8d49b98dfd
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/release-notes/15.0.0-beta.14.md:3

Opportunity (documentation drift). The beta.14 release note does not mention the API this change removes. Trigger (produced): a beta.13 consumer upgrades to beta.14. Tag v15.0.0-beta.13 ships the public type GeneratedMediatorAttribute and emits MediatorManifest.Version, Requests and Request(). This branch removes them at version 15.0.0-beta.14, which has no GitHub release yet. Impact: code that uses them stops compiling, and the note for that version does not say why. The edits to 15.0.0.md and 15.0.0-beta.2.md also drop the old names. Fix: add a short paragraph to 15.0.0-beta.14.md. It should say that GeneratedMediatorAttribute, its emitted assembly marker, and the typed MediatorManifest members (Version, Kind*, Requests, Request, RequestEntry) are removed. It should tell readers to use MediatorManifest.Json and to detect the generator with TimeWarpMediatorGenerator and TimeWarpMediatorNamespace. Recurrence: none proposed.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: agent.md:22

Opportunity (documentation drift). The descriptions of `dev pack` omit the new gate. Trigger (produced): a reader or agent looks up what `dev pack` checks. The agent.md:22 row ends at the consumer that must print `package-pong`, and documentation/overview.md:28-32 says the smoke builds and sends one request. Neither says that a second build must fail with TWM004. Impact: the proof this task adds is recorded only in Design regions, and a TWM004 smoke failure looks unexplained. Fix: add one sentence to each place, for example: a second build sends a scoped request through the unscoped sender and must fail with TWM004, which proves the packed analyzer reports errors. Recurrence: none proposed.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-mediator-generators/manifest-emitter.cs:116

Opportunity. Deleting EmitRequestEntries and CSharpString left two consecutive blank lines at lines 116-117 and again at 167-168. Trigger (produced): the deletions in this diff. These are the only such gaps after a closing brace in source/. Impact: formatting only. Fix: delete one blank line at each place. Recurrence: none proposed.

## Reviewer summary

Round 1 reviewed commit 56a6503f against task 074 and task 058 T14. I found no bugs, but two suggestions and one nit are open. No misread: the implementer restatement matches the task.

All three checklist items are done:
- `dev pack` now runs a second smoke build that scopes SmokePing and its handler, keeps the unscoped sender, and must fail with `error TWM004:`.
- `GeneratedMediatorAttribute` and its emission are gone.
- The typed manifest members are gone, and the smoke program and tests read the JSON.

Nuru's detector reads `TimeWarpMediatorGenerator` and `TimeWarpMediatorNamespace`, as the documents now say. Searches of the nuru, state, ganda and flow repos found no reader of the removed members. A trial merge with origin/master, including task 071, has no conflicts and leaves no reference to them.

Open findings:
- M1: the beta.14 release note omits the removed public API.
- M2: `agent.md` and `documentation/overview.md` do not mention the TWM004 build.
- M3: stray double blank lines in `manifest-emitter.cs`.

I ran no build, tests, pack or audit. The implementer recorded a clean build, a passing `dev pack` and a passing audit. The changed xUnit tests were only compiled, so CI must be green before merge. I read the new ScopeProbe assertion against its types and expect it to pass.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
