# Decide between one message graph and a test that compares two

## Description

The analyzer and the generator each build their own graph of messages, and nothing checks that they agree.

## Depends on

- 065
- 067
- 076

## Checklist

- [ ] Compare what is left of the symbol walk with the cost of running the generator's graph in the analyzer. Then do one of these:
  - Run the generator's graph in the analyzer, and delete the symbol walk.
  - Keep both, and add a test that runs both over the same sources and compares the results.

## Constraints

- Task 087 needs behavior constraint rules in the analyzer. That is an argument for the first option.
- If the choice is still contested then, it suits a `tw-consensus-debate` in that task.
- Task 086 in the backlog also changes behavior matching. The review put it first, but no repository of ours needs it, so this does not wait for it. Do not run the two at the same time.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T19 of the repository review in task 058. Read `repo-review/recommendations.md` and `repo-review/decisions.md` there, and the findings RR-discovery-05 in `repo-review/disposition.md`, first. The review looked at the code of snapshot 202c76e8, so check that each place still looks the same.
