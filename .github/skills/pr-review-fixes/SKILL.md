---
name: pr-review-fixes
description: 'Addresses code review feedback, including Copilot review comments, and failed GitHub Actions checks on a pull request. Use when asked to fix PR feedback or failing checks.'
---

# Pull request review fixes

1. Use GitHub to inspect the pull request's review comments and check statuses. Confirm the repository, PR, and target branch before changing anything.
2. Reproduce each actionable comment or failed check. Fix it or explain clearly why no code change is appropriate.
3. Run `dotnet build` and `dotnet test` and report their outcomes.
4. Commit fixes using `fix(<KEY>): address review comments` when a Jira key is available, then push to the same PR branch.
5. Reply to every addressed review comment with the change or rationale. Do not merge the PR.

Never overwrite unrelated local changes. Report unresolved feedback or checks rather than implying they were addressed.