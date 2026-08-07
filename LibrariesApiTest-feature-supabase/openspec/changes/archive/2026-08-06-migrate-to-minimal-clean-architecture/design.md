## Context

See `proposal.md` for motivation. The current solution has four projects with N-layer dependency flow:

```text
HackerRank1.Api -> HackerRank1.BusinessLogic -> HackerRank1.DataAccess -> HackerRank1.Entities
              \-> HackerRank1.DataAccess
              \-> HackerRank1.Entities
```

Current coupling points that matter for the migration:

- `HackerRank1.BusinessLogic` references `HackerRank1.DataAccess`, `LibraryContext`, and EF Core query APIs.
- `TokenGenerator` lives in business logic but depends on JWT framework packages.
- API controllers currently bind or return persistence/domain models in places.
- `Startup` configures EF Core provider details and startup migration behavior directly.
- Integration tests replace `LibraryContext` directly with SQLite in-memory.
- Some test-described behavior is currently incomplete, including book creation and library deletion.

Minimal Clean Architecture target:

```text
                    ┌──────────────────────┐
                    │ HackerRank1.Api       │
                    │ HTTP + composition    │
                    └──────────┬───────────┘
                               │
                               ▼
                    ┌──────────────────────┐
                    │ HackerRank1.Application│
                    │ use cases + ports     │
                    └──────────┬───────────┘
                               │
                               ▼
                    ┌──────────────────────┐
                    │ HackerRank1.Domain    │
                    │ entities + rules      │
                    └──────────────────────┘

                    ┌──────────────────────┐
                    │ HackerRank1.Infrastructure│
                    │ EF Core + JWT adapters│
                    └──────────┬───────────┘
                               │ implements
                               ▼
                    Application abstractions
```

## Goals / Non-Goals

**Goals:**

- Create a minimal Clean Architecture project shape: `Api`, `Application`, `Domain`, and `Infrastructure`.
- Move core entities and business rules into `Domain` without framework dependencies.
- Move use cases, DTOs, service result contracts, and interfaces/ports into `Application`.
- Move EF Core context, migrations, provider registration, repositories, and JWT implementation into `Infrastructure`.
- Keep the API as a thin delivery/composition adapter.
- Preserve existing route paths, payload field names, status codes, and integration-test behavior.
- Complete behavior already expected by tests when necessary to keep the migration verifiable.

**Non-Goals:**

- Do not introduce MediatR, CQRS, event sourcing, or a generic repository framework.
- Do not add new runtime dependencies solely for architecture style.
- Do not replace the hard-coded authentication source with Supabase/Auth or database-backed users in this change.
- Do not redesign public API routes.
- Do not add broad domain modeling beyond `Library`, `Book`, and the current auth token workflow.

## Decisions

### Decision 1: Rename by responsibility, not by old layer names

Use Clean Architecture names for projects:

- `HackerRank1.Domain`
- `HackerRank1.Application`
- `HackerRank1.Infrastructure`
- `HackerRank1.Api`

This may be implemented by creating new projects and moving code, or by renaming existing projects if that is less risky. The final dependency graph matters more than the exact migration mechanics.

Alternatives considered:

- Keep `BusinessLogic`, `DataAccess`, and `Entities` names: lower churn but preserves N-layer vocabulary and makes the architecture less clear.
- Full enterprise naming with separate `Contracts`, `Persistence`, and `Security` projects: clearer separation but too much structure for this small API.

### Decision 2: Put abstractions in Application, implementations in Infrastructure

Application should define interfaces such as persistence access and token generation. Infrastructure should implement those interfaces using EF Core and JWT packages.

Expected examples:

- Application owns `ILibraryRepository` / `IBookRepository` or narrower use-case ports.
- Application owns `ITokenService` if token creation is needed by an auth use case.
- Infrastructure implements those interfaces using `LibraryContext` and JWT framework types.

Alternatives considered:

- Let Application use `LibraryContext` directly: simpler, but not Clean Architecture.
- Add repository abstractions for every possible operation before they are used: more ceremony than needed. Keep interfaces minimal and use-case driven.

### Decision 3: Keep controllers thin and compatible

Controllers should continue to own HTTP routing and status-code mapping. They should call Application services/use cases, not EF Core or infrastructure classes directly.

Compatibility constraints:

- Existing route paths stay stable.
- Existing JSON field names stay stable.
- Integration-test expectations remain the verification baseline.
- Missing behavior required by tests can be implemented as part of the migration because the architecture must be verifiable.

Alternatives considered:

- Rewrite API endpoints around a new route design: out of scope and risky.
- Keep returning EF entities directly: less mapping, but preserves persistence leakage.

### Decision 4: Keep Domain small and persistence-friendly, but framework-free

Domain should contain `Library` and `Book` entities, with minimal invariants if useful. Avoid EF Core attributes and infrastructure-specific navigation behavior unless absolutely required; prefer EF configuration in Infrastructure.

Alternatives considered:

- Rich domain model immediately: unnecessary for current CRUD-style workflows.
- Anemic persistence models only: acceptable short term, but Domain still must be independent from EF/API concerns.

### Decision 5: Preserve migration safety through small checkpoints

The apply phase should migrate in checkpoints:

1. Establish new project references and compile.
2. Move Domain types and compile.
3. Move Application contracts/use cases and compile.
4. Move Infrastructure persistence/security implementations and compile.
5. Rewire API and tests, then run integration tests.

This reduces the chance of a large broken rename/refactor with unclear failure points.

Alternatives considered:

- Big-bang move all files and fix compile errors at the end: faster if perfect, but high-risk in this codebase.

## Risks / Trade-offs

- [Risk] Project renames/moves can break namespaces, test references, and migrations. -> Mitigation: migrate in compileable checkpoints and update solution/project references deliberately.
- [Risk] EF migrations may be tied to the old `LibraryContext` namespace. -> Mitigation: keep migration files with Infrastructure and verify migration discovery during tests.
- [Risk] DTO placement can become confusing between API and Application. -> Mitigation: keep request/response contracts in Application unless they are purely HTTP-specific.
- [Risk] Over-abstraction can make the small project harder to understand. -> Mitigation: create only abstractions used by current use cases.
- [Risk] Existing tests currently substitute `LibraryContext` directly. -> Mitigation: update tests to substitute Infrastructure persistence registration or context in one composition seam.
- [Risk] Current application behavior is incomplete relative to tests. -> Mitigation: complete only the tested behaviors needed to verify the architecture migration.

## Migration Plan

1. Create or rename projects to the Minimal Clean target shape and update the solution.
2. Move entities into Domain and remove framework-specific dependencies from Domain.
3. Move DTOs, service results, use-case interfaces, and application services into Application.
4. Define Application persistence/security abstractions needed by current workflows.
5. Move EF Core context, migrations, repository implementations, provider registration, and JWT token generation into Infrastructure.
6. Rewire API dependency injection as the composition root and keep controllers focused on HTTP mapping.
7. Update integration tests to use the new composition seam and verify existing behavior.
8. Validate project references to confirm inward dependency direction.

Rollback strategy: keep the migration in discrete commits/checkpoints during implementation. If a checkpoint fails, revert that checkpoint rather than partially mixing N-layer and Clean Architecture dependencies.
