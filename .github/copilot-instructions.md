# Copilot instructions

## Project

- Stack: ASP.NET Core Web API on .NET 8, organized into API, Application, Domain, and Infrastructure layers; EF Core with PostgreSQL; xUnit tests.
- Keep dependencies flowing through the existing layers and follow the established code and naming style.
- Run tests with `dotnet test`.
- Start the local stack with `docker compose up -d` from the repository root. The API is published on port `8080`; Swagger UI is at `http://127.0.0.1:8080/swagger`.

## Implementation rules

- Use asynchronous APIs for database operations and propagate cancellation tokens where supported.
- Return appropriate HTTP status codes and validate incoming requests.
- Change the database schema only through EF Core migrations.
- Never add credentials, tokens, or other secrets to source code, configuration committed to the repository, or logs.
- Preserve the existing architecture and style; do not introduce unrelated changes.

## Test-driven development

Use TDD: write or update tests first (Red), implement the smallest change that makes them pass (Green), then refactor while keeping the tests green.

## Branches and commits

- Name feature branches `feature/<KEY>-<description>`.
- Use commit prefixes `test(KEY): ...`, `feat(KEY): ...`, `refactor(KEY): ...`, or `fix(KEY): ...` as appropriate.
- Never merge a pull request into `main`; a human performs merges.

## Copilot code review

Check changes against acceptance criteria, test coverage and results, HTTP status codes, input validation, and accidental exposure of secrets.