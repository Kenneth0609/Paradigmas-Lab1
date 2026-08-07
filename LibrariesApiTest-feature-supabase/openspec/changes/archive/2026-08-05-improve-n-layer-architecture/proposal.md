## Why

The project already uses a layered ASP.NET Core structure, but the boundaries are inconsistent: the API layer reaches into data-access concerns, controllers bind domain entities directly, and service contracts do not consistently protect persistence details from HTTP behavior. Strengthening the N-layer architecture will make the codebase easier to extend, test, and evolve without turning this small application into a heavier Clean Architecture rewrite.

## What Changes

- Formalize the expected responsibilities of the API, business logic, data access, and entities/contracts layers.
- Introduce clear service contracts for library, book, and authentication workflows so controllers coordinate HTTP concerns while services own application behavior.
- Move database lifecycle and persistence decisions behind explicit infrastructure/data-access boundaries instead of scattering them through request handling.
- Standardize DTO usage at API boundaries so external requests and responses do not depend directly on EF Core entity types.
- Preserve the current API routes and externally observable library/book behavior unless required by existing tests or explicit follow-up requirements.
- Avoid a full Clean Architecture conversion; this change improves the current N-layer architecture incrementally.

## Capabilities

### New Capabilities
- `application-architecture`: Defines the required layered responsibilities, dependency direction, API boundary contracts, and persistence isolation for the application.

### Modified Capabilities

None.

## Impact

- Affected projects: `HackerRank1.Api`, `HackerRank1.BusinessLogic`, `HackerRank1.DataAccess`, and `HackerRank1.Entities`.
- Affected areas: controller input/output models, service interfaces, EF Core context usage, dependency injection setup, startup database migration behavior, and integration-test seams.
- No new external runtime dependency is planned.
- No route removal or intentional breaking API change is planned.
