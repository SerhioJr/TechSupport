---
name: aspnet-unit-tests
description: 'Creates or extends xUnit unit tests for ASP.NET Core Web API controllers and services using the project’s TDD conventions. Use when asked to write or improve tests.'
---

# ASP.NET unit tests

1. Find the class under test and inspect its dependencies and nearby tests.
2. Add `<ClassName>Tests.cs` to the corresponding existing test project.
3. Write one focused test per acceptance criterion. Name tests `Method_Scenario_Outcome`.
4. Follow the existing Arrange/Act/Assert pattern. Use mocks or fakes already established in the repository; do not require a live PostgreSQL database for unit tests.
5. Run `dotnet test` and report the result.

See [testing conventions](references/testing-conventions.md) and [the controller test example](examples/TicketsControllerTests.cs).