---
name: swagger-api-check
description: 'Verifies an implemented API endpoint in Swagger UI with Playwright and compares its response with Jira acceptance criteria. Use after API changes or when asked to check an endpoint.'
---

# Swagger API check

1. Start or rebuild the stack with `docker compose up -d --build` from the repository root.
2. Read the API URL and port mapping from `docker-compose.yaml`; open its `/swagger` page with the Playwright browser.
3. Find the endpoint, use **Try it out**, provide a representative request, and select **Execute**.
4. Capture a screenshot and compare the response status and JSON with the Jira acceptance criteria.
5. Report the result and any discrepancy; include a concise verification summary in the pull request description when one is being prepared.

Do not claim the endpoint passed if the service could not start or the request could not be completed.