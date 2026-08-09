## Why

The current solution uses a Minimal Clean Architecture split that is clear but increasingly organized by technical layer rather than by feature workflow. Migrating to Vertical Slice Architecture will make each library, book, and authentication behavior easier to evolve independently while preserving the current HTTP API contract.

## What Changes

- Reorganize application behavior around feature slices instead of broad service classes grouped by layer.
- Keep the public API routes, payload field names, response fields, authentication expectations, and status-code semantics compatible with existing supported behavior.
- Move request handling, validation/business workflow decisions, result mapping, and persistence access for each feature into cohesive slice-oriented units.
- Preserve infrastructure boundaries so EF Core, PostgreSQL, migrations, and JWT implementation details remain outside domain/application workflow decisions.
- Reduce cross-feature coupling by avoiding shared services unless behavior is genuinely reusable across slices.
- Keep the migration pragmatic: do not introduce CQRS/MediatR or a new framework dependency unless a later accepted design explicitly justifies it.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `application-architecture`: Changes the architectural contract from Minimal Clean Architecture organized primarily by layers to a Vertical Slice Architecture organized primarily by feature workflows while preserving dependency isolation and API compatibility.

## Impact

- Affected projects: `HackerRank1.Api`, `HackerRank1.Application`, `HackerRank1.Domain`, `HackerRank1.Infrastructure`, and integration test projects.
- Affected areas: controller delegation, application service organization, DTO/request placement, repository usage patterns, dependency injection registration, architecture tests/review expectations, and integration-test composition seams.
- Public API behavior is intended to remain compatible for library, book, and login workflows.
- No new external runtime dependency is planned by default.
