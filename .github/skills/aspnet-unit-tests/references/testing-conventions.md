# Testing conventions

- Test framework: xUnit (`[Fact]`) with the global `Xunit` using in the test project.
- Mocking: Moq (`Mock<T>`, `Setup`, and `Verify`) for service and repository dependencies; SQLite is available for EF Core tests.
- Structure: arrange dependencies and inputs, act once, then assert the returned value/status and relevant interactions.
- Naming: existing tests use descriptive names such as `CreateTicket_WhenRequestIsValid_Returns201WithLocation` (method, scenario, expected outcome separated by underscores).
- Test project: `tests/SupportTicketSystem.Application.Tests`, targeting `net8.0`.
- Existing controller tests assert concrete ASP.NET Core result types and status codes. Keep unit tests independent of a running PostgreSQL instance; use local fakes/mocks or the existing SQLite setup instead.