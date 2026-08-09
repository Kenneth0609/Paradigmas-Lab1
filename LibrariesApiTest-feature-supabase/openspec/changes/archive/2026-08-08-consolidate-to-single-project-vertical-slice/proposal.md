## Why

The current multi-project architecture protects dependency direction, but it adds friction for a small API where most changes span controllers, handlers, abstractions, repositories, and dependency injection. Consolidating to one main ASP.NET Core project with vertical-slice folders will make the code easier to navigate while preserving the supported HTTP behavior.

## What Changes

- Collapse the runtime application into a single main project organized by folders rather than separate `Api`, `Application`, `Domain`, and `Infrastructure` projects.
- Keep vertical slices as the primary organization for library, book, and authentication workflows.
- Move data access, domain models, security, migrations, shared common types, and feature slices under the main web/API project.
- Remove project-reference dependency complexity for the runtime application while keeping clear folder boundaries and reviewable conventions.
- Preserve existing public route paths, request fields, response fields, authentication expectations, and status-code semantics.
- Keep integration tests as separate test projects.
- Do not introduce a mediator, CQRS framework, endpoint framework, or new runtime dependency as part of this consolidation.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `application-architecture`: Changes the architecture contract from separate Clean Architecture projects to a single-project vertical-slice monolith with folder-enforced boundaries and preserved API compatibility.

## Impact

- Affected projects: `HackerRank1.Api`, `HackerRank1.Application`, `HackerRank1.Domain`, `HackerRank1.Infrastructure`, solution/project references, and integration test project references.
- Affected areas: namespaces, file locations, DI registration, EF Core migration ownership, JWT service location, feature slices, shared common types, and test imports.
- Public API behavior is intended to remain compatible for libraries, books, and login.
- This change may supersede or simplify the previously completed but unarchived `migrate-to-vertical-slice-architecture` change by removing the multi-project boundary it preserved.
