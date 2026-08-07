## Context

See `proposal.md` for motivation. The current solution is already split into API, business logic, data access, and entities projects. The main architectural issue is not the number of projects; it is that responsibilities leak across boundaries:

- Controllers bind persistence entities directly in some endpoints.
- Service interfaces expose simple CRUD-style methods but do not clearly model operation outcomes.
- Business services directly use the EF Core context, which is acceptable for a small N-layer application only if controllers remain separated from persistence details.
- API startup currently owns database-provider setup and startup migration behavior.
- Integration tests replace persistence setup, so testability depends on keeping this composition seam clean.

Target shape:

```text
HTTP/API
  │ route binding, auth, status codes
  ▼
Application Services
  │ workflows, validation, result outcomes
  ▼
Data Access
  │ EF Core context, migrations, database provider setup
  ▼
Database

Shared Contracts / Entities
  │ DTOs, settings, domain/persistence models used intentionally by layers
```

## Goals / Non-Goals

**Goals:**

- Preserve the existing N-layer solution structure while making layer responsibilities explicit.
- Keep the API layer thin: routing, authorization, request/response mapping, and status-code translation.
- Make the business layer own resource-existence decisions and workflow outcomes.
- Keep EF Core and database-provider setup centralized behind the data-access/composition boundary.
- Standardize API-facing DTO usage for request and response bodies.
- Keep integration-test provider substitution straightforward.

**Non-Goals:**

- Do not convert the project to full Clean Architecture or CQRS.
- Do not add a new external dependency solely for architecture enforcement.
- Do not replace JWT authentication with Supabase Auth in this change.
- Do not change route paths or intentionally break existing clients.
- Do not introduce a repository layer unless it directly reduces coupling in the current codebase.

## Decisions

### Decision 1: Keep the existing four-project N-layer shape

Use the current projects as the architectural boundary: API, BusinessLogic, DataAccess, and Entities. Improve contracts and responsibilities inside that shape instead of introducing new projects.

Alternatives considered:

- Full Clean Architecture with Domain/Application/Infrastructure/Web projects: clearer dependency inversion, but too large for the current scope and would obscure the exercise-style API completion work.
- Single-project simplification: less ceremony, but loses the N-layer structure the project is already using and the user explicitly wants to improve.

### Decision 2: Treat the API project as the delivery/composition layer

Controllers should only coordinate HTTP concerns. Startup/composition may reference infrastructure to wire dependencies, but endpoint handlers should not configure persistence or expose persistence-only assumptions.

The API layer should:

- Bind request DTOs.
- Call application service methods.
- Map service outcomes to HTTP status codes.
- Return response DTOs or stable response shapes.

The API layer should not:

- Query the database directly.
- Require clients to submit persistence navigation properties.
- Use EF Core entity state as HTTP behavior.

Alternatives considered:

- Allow controllers to use EF Core directly for simple CRUD: faster short term, but collapses the layer boundary and makes tests more brittle.

### Decision 3: Use explicit service outcomes rather than exception-driven control flow

Application services should represent outcomes such as success, not found, validation failure, and unauthorized/forbidden where relevant. Controllers can then map these outcomes consistently to HTTP responses.

This can be implemented minimally with small result types/enums in the business/contracts area rather than a large mediator or functional-result library.

Alternatives considered:

- Throw exceptions for not-found or validation results: simpler method signatures, but less explicit and harder to map consistently.
- Return raw entities/null everywhere: current style is simple but makes controllers guess whether null means missing, invalid, unauthorized, or internal failure.

### Decision 4: Keep EF Core inside DataAccess and business services, not controllers

For this project size, business services may continue to use the EF Core context from the data-access project. A repository abstraction is not required unless the service logic becomes difficult to test or the data store must become replaceable beyond integration-test provider substitution.

The important boundary is that controllers talk to services, and services centralize persistence interactions.

Alternatives considered:

- Add repository interfaces for every entity immediately: more textbook N-layer, but adds indirection without clear current value.
- Move all queries into controllers: violates the intended architecture.

### Decision 5: Centralize persistence registration and migration behavior

Database-provider configuration should be registered through a data-access/composition helper so `Startup` stays declarative. Startup may still invoke the composition helper because it is the application composition root.

Startup migration behavior should be made intentional and isolated. If automatic migration remains, it should happen through a single data-access lifecycle path so tests and production can reason about it.

Alternatives considered:

- Leave all EF configuration inline in Startup: works, but keeps API startup coupled to provider details.
- Remove automatic migrations entirely: cleaner production posture, but may be a behavior change for local/test environments and should be considered separately if desired.

### Decision 6: Standardize DTOs at API boundaries

Requests and responses should use DTOs/forms that represent the API contract. Persistence entities can remain in the shared entities project for now, but endpoint input/output should not force clients to understand database relationships or EF navigation properties.

Alternatives considered:

- Continue binding persistence entities directly: fewer mapping lines, but couples external JSON shape to storage models.
- Add AutoMapper: unnecessary external dependency for the current small model set.

## Risks / Trade-offs

- [Risk] Adding result types and DTO mapping may feel verbose for a small API. → Mitigation: keep result objects minimal and local to the service contract needs.
- [Risk] Leaving services dependent on EF Core is not pure dependency inversion. → Mitigation: this remains acceptable for N-layer architecture; add repositories only if real pressure appears.
- [Risk] Moving persistence setup can affect integration-test bootstrapping. → Mitigation: keep a clear provider-substitution seam and validate with existing integration tests.
- [Risk] DTO standardization may accidentally change JSON shapes. → Mitigation: preserve existing field names and route semantics unless a spec explicitly changes them.
- [Risk] Automatic migrations at startup can be unsafe in production. → Mitigation: isolate the behavior now and leave disabling/changing deployment migration policy as a separate explicit decision if needed.

## Migration Plan

1. Add or reorganize API DTOs/contracts without removing existing route support.
2. Refactor controllers to call service methods and map explicit service outcomes.
3. Adjust business service interfaces to own workflow decisions and not-found handling.
4. Centralize data-access registration and migration lifecycle behavior.
5. Verify the dependency direction and run integration tests against the substitute test provider.

Rollback strategy: because this is an internal architecture refactor, rollback can revert the service-contract, controller-mapping, and data-access registration changes while preserving route behavior.
