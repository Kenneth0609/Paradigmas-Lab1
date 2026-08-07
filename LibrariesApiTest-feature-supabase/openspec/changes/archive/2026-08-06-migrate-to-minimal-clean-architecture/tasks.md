## 1. Baseline And Safety Checks

- [x] 1.1 Record current public routes, supported payload fields, authentication expectations, and integration-test expectations before moving code.
- [x] 1.2 Run the current relevant integration test project to establish the failing/passing baseline and identify behavior that must be preserved or completed.
- [x] 1.3 Confirm the current project references and package references that violate Minimal Clean Architecture dependency direction.

## 2. Project Structure

- [x] 2.1 Create or rename projects to the target `HackerRank1.Domain`, `HackerRank1.Application`, `HackerRank1.Infrastructure`, and `HackerRank1.Api` structure.
- [x] 2.2 Update the solution file and project references so `Domain` has no project dependencies, `Application` depends only on `Domain`, `Infrastructure` depends on `Application` and `Domain`, and `Api` depends on `Application` and `Infrastructure` for composition.
- [x] 2.3 Move package references so EF Core, Npgsql, JWT implementation packages, and ASP.NET Core MVC packages are not referenced by `Domain` or `Application` unless explicitly required by abstractions.

## 3. Domain Layer

- [x] 3.1 Move `Library` and `Book` entities into `HackerRank1.Domain` with framework-free namespaces and no API dependencies.
- [x] 3.2 Remove or replace EF-specific annotations/navigation requirements from Domain entities where Infrastructure configuration can own persistence mapping.
- [x] 3.3 Verify `HackerRank1.Domain` builds without EF Core, ASP.NET Core, JWT, or database-provider package references.

## 4. Application Layer

- [x] 4.1 Move API-stable DTO/contracts for library, book, authentication, and token responses into `HackerRank1.Application` unless a contract is purely HTTP-specific.
- [x] 4.2 Add minimal service result/outcome contracts for success, not found, validation failure, and unauthorized outcomes.
- [x] 4.3 Define minimal Application abstractions for current persistence needs, such as library/book repository or workflow-specific ports.
- [x] 4.4 Define a token-generation abstraction needed by the authentication workflow.
- [x] 4.5 Move or recreate current library, book, and authentication workflows as Application services/use cases that depend only on Domain and Application abstractions.
- [x] 4.6 Verify `HackerRank1.Application` builds without referencing Infrastructure, DataAccess, EF Core, ASP.NET Core MVC, Npgsql, or JWT implementation packages.

## 5. Infrastructure Layer

- [x] 5.1 Move `LibraryContext`, EF Core migrations, and provider-specific persistence setup into `HackerRank1.Infrastructure`.
- [x] 5.2 Implement Application persistence abstractions using EF Core and the existing PostgreSQL provider configuration.
- [x] 5.3 Move JWT token generation into an Infrastructure implementation of the Application token abstraction.
- [x] 5.4 Add Infrastructure dependency-injection registration for persistence, repositories/adapters, security adapters, and migration lifecycle behavior.
- [x] 5.5 Verify migrations are still discoverable and usable after namespace/project moves.

## 6. API Layer

- [x] 6.1 Refactor controllers to call Application services/use cases instead of DataAccess, EF Core, or Infrastructure implementation classes directly.
- [x] 6.2 Refactor controllers to bind stable request contracts and map Application outcomes to HTTP responses consistently.
- [x] 6.3 Preserve existing route paths, HTTP methods, payload field names, authentication expectations, and response/status semantics.
- [x] 6.4 Update `Startup`/composition root to register Application and Infrastructure services without embedding EF Core provider details in endpoint handlers.

## 7. Tested Behavior Completion

- [x] 7.1 Complete book creation behavior for `POST /api/libraries/{libraryId}/books` if still missing after the architecture move.
- [x] 7.2 Complete library deletion behavior for `DELETE /api/libraries/{libraryId}` if still missing after the architecture move.
- [x] 7.3 Ensure book listing reports not found for missing parent libraries while preserving empty-list behavior for existing libraries with no books.

## 8. Test Adaptation And Verification

- [x] 8.1 Update integration tests to reference the new Domain/Application/Infrastructure namespaces and composition seam.
- [x] 8.2 Ensure integration tests can substitute test persistence without changing API controllers or Application services.
- [x] 8.3 Run the relevant integration test project and resolve regressions.
- [x] 8.4 Verify project references preserve inward Clean Architecture dependency direction.
- [x] 8.5 Run `openspec validate migrate-to-minimal-clean-architecture --strict` and resolve any planning/spec validation issues.
