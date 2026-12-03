# Round 3 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: tests/timewarp-mediator-generators-compilation-tests/publish-resume-tests.cs
- Description (round 1): no test reached the multi-type fast path or its resume path.
- Disposition notes: Fixed in round 2. The merge did not change `publish-resume-tests.cs` or the publish emission. That class is included in the 111 compilation tests recorded on the merged head.
- Source: general

### M2 — Severity: suggestion — Status: fixed
- File: documentation/architecture.md:86
- Description (round 1): the docs described `HandlerCache` as request-only.
- Disposition notes: Fixed in round 2. After the merge, the text still matches `NotificationCacheProperties` and does not conflict with the chain text from 035-002.
- Source: general

## New findings

None. The merge resolution moves 035-002's chain emitters into `mediator-emitter.chain.cs` with byte-identical bodies. It keeps this task's publish and cache code unchanged. The three verdicts were recorded on the final generated code.

## Duplicates / conflicts

- None. One reviewer.

## Notes

- No targeted command was run. The one comparison was a read-only `git show` and `diff` of the moved chain methods. It was not a gate.
- Recorded gates on merged head `7ef8107` came from `## Results` and were not re-run: build green; compilation tests 111 passed; generator tests 53 passed; audit pass; `interface-publish` `win` (0.5573); `scoped-publish` `noise` (0.9964); `state-pipeline` `noise` (0.9315).
