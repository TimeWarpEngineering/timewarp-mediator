# Disable routine Dependabot NuGet version PRs

## Description

Ganda handles routine NuGet upgrades and respects SDK compiler ceilings (056/057). The coordinator closed #151 and verified alerts and automatic security fixes. Leave GitHub settings alone. Ganda audit implementation is separate. No release.

## Checklist

- [ ] Add only `open-pull-requests-limit: 0` to the nuget entry in `.github/dependabot.yml` to stop routine version PRs while retaining security updates.
- [ ] Parse before and after YAML. Assert the numeric NuGet limit is zero and removing that key restores exact parsed equality, including weekly github-actions, both groups and all other settings.
- [ ] Check the diff and record verification in work.md.
