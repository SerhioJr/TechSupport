---
name: jira-story-workflow
description: 'Runs the full Jira User Story workflow from requirements and planning through TDD, pull request, and Jira updates. Use when asked to implement a Jira issue by key, such as KEY-12.'
---

# Jira story workflow

1. Use the Atlassian integration to read the issue description, acceptance criteria, and comments. Move it to In Progress and add the comment `Copilot Agent розпочав роботу` when those actions are available.
2. Inspect the repository and present a plan listing affected files and tests for each acceptance criterion. Wait for confirmation before editing.
3. Check the current branch and working tree. Do not discard local changes. If safe to proceed, update from `main` and create `feature/<KEY>-<description>`; stop and ask if local changes or branch state could be overwritten.
4. Follow `aspnet-unit-tests`: add tests first and commit them, implement the change and commit it, then refactor and commit if needed. Use the repository's commit conventions.
5. Follow `swagger-api-check` to verify the changed endpoint when applicable.
6. Push the feature branch and open a pull request targeting `main` through GitHub. Use `<KEY>: <summary>` as the title. Include the Jira link, changes made, an acceptance-criteria checklist, and test results in the description. Never merge the pull request.
7. Comment on the Jira issue with the pull request link and move it to In Review if that status is available.

Report unavailable integrations or failed Jira/GitHub actions explicitly; do not claim an update succeeded unless it did.