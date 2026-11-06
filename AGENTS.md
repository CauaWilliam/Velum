
# Velum - Development Instructions

## Project Context
Velum is a family care management SaaS built with C# and .NET.

## Architecture
The project follows Clean Architecture principles.

- Velum.API: HTTP endpoints and API configuration.
- Velum.Application: UseCases, DTOs and application interfaces.
- Velum.Domain: Entities and business rules.
- Velum.Infra: Database access and repository implementations.

## General Rules
- Follow the existing project conventions.
- Keep changes minimal and focused.
- Do not modify production code when the task only requests tests.
- Do not introduce unnecessary dependencies.
- Do not duplicate existing functionality.

## Unit Testing
- Use xUnit for unit tests.
- Use Moq for mocking dependencies.
- Test UseCases independently.
- Cover successful execution.
- Cover invalid inputs and business rule violations.
- Cover missing entities and repository failures.
- Verify repository and service interactions when relevant.
- Use descriptive test names.

## Important
- Never assume business rules that are not present in the code.
- Inspect the actual implementation and its dependencies before writing tests.
- Execute dotnet test after creating or modifying tests.
- Explain any test that cannot be implemented without changing production code.
