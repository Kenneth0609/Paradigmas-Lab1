## Why

The current application is organized as an N-layer ASP.NET Core solution, but business logic depends directly on EF Core/data access and framework-specific helpers. Migrating cautiously to Minimal Clean Architecture will protect domain/application logic from infrastructure details while preserving the existing API behavior and test expectations.

## What Changes

- Replace the current outward dependency flow with Clean Architecture dependency direction: API and Infrastructure depend inward on Application and Domain.
- Introduce a minimal Domain layer for core entities and domain rules.
- Introduce a minimal Application layer for use cases, DTO/contracts, service outcomes, and persistence/security abstractions.
- Move EF Core `DbContext`, migrations, provider configuration, and repository implementations to Infrastructure.
- Move JWT token generation behind an Application abstraction with Infrastructure implementation.
- Keep API controllers as delivery adapters that map HTTP requests/responses to Application use cases.
- Preserve existing route paths, supported request fields, status-code semantics, and integration-test behavior unless a test exposes already-missing behavior that must be completed.
- Avoid CQRS/MediatR/full enterprise patterns; this is a cautious Minimal Clean migration.

## Capabilities

### New Capabilities

None.

### Modified Capabilities
- `application-architecture`: Changes the required architecture contract from N-layer boundaries to Minimal Clean Architecture with inward dependency direction and explicit infrastructure adapters.

## Impact

- Affected projects: `HackerRank1.Api`, `HackerRank1.BusinessLogic`, `HackerRank1.DataAccess`, and `HackerRank1.Entities`.
- Expected project shape may change to `HackerRank1.Api`, `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure`.
- Affected areas: project references, service interfaces, DTO placement, EF Core context access, migrations, JWT token generation, dependency injection, and integration-test provider substitution.
- No new external runtime dependency is planned.
- No intentional breaking change to public HTTP routes or payload compatibility is planned.
