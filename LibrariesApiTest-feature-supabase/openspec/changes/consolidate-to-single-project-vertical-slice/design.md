## Context

See `proposal.md` for motivation. The current codebase has already moved workflow behavior toward vertical slices, but the runtime application still spans four projects: `HackerRank1.Api`, `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure`.

Current runtime dependency shape:

```text
HackerRank1.Api
  -> HackerRank1.Application
  -> HackerRank1.Infrastructure

HackerRank1.Application
  -> HackerRank1.Domain

HackerRank1.Infrastructure
  -> HackerRank1.Application
  -> HackerRank1.Domain
```

Target runtime shape:

```text
HackerRank1.Api
  Features/
  Data/
  Domain/
  Security/
  Common/
```

Integration tests remain separate projects. The current active `migrate-to-vertical-slice-architecture` change is complete but unarchived; this consolidation should be treated as the next simplification step or as a superseding direction before final archive sequencing.

## Goals / Non-Goals

**Goals:**

- Make `HackerRank1.Api` the only runtime application project.
- Keep tests in separate test projects.
- Move feature slices, domain models, EF Core context, migrations, JWT service, and shared common types into the main project.
- Remove runtime project references between `Api`, `Application`, `Domain`, and `Infrastructure`.
- Prefer direct, local dependencies inside a slice over repository/port abstractions that only existed to cross project boundaries.
- Preserve existing route paths, request/response field names, response bodies, and status codes.

**Non-Goals:**

- Do not introduce MediatR, CQRS frameworks, endpoint frameworks, or validation libraries.
- Do not redesign public routes or split API versions.
- Do not replace EF Core, PostgreSQL/Supabase, migrations, or JWT behavior.
- Do not solve secret management or production migration strategy in this change.
- Do not add architectural test tooling solely to enforce folder boundaries.

## Decisions

### Decision 1: Keep `HackerRank1.Api` as the single runtime project

Use the existing web project as the consolidation target because it already owns hosting, controllers, configuration, middleware, Swagger, and startup composition.

Target folder layout:

```text
src/HackerRank1.Api/
  Common/
    ServiceResult.cs
  Data/
    LibraryContext.cs
    Migrations/
  Domain/
    Book.cs
    Library.cs
  Features/
    Authentication/Login/
    Books/Create/
    Books/GetByLibrary/
    Libraries/Create/
    Libraries/Delete/
    Libraries/GetAll/
    Libraries/GetById/
    Libraries/Update/
  Security/
    JwtSettings.cs
    JwtTokenService.cs
  Controllers/
  Program.cs
  Startup.cs
```

Rationale: this minimizes hosting churn and produces the simplest mental model: one runtime project, feature folders inside it.

Alternatives considered:

- Create a new `HackerRank1.Web` project and move everything there: cleaner name, but unnecessary solution churn.
- Keep `Domain` as a second project: more protection, but the user specifically wants fewer projects and dependencies.

### Decision 2: Remove repository abstractions unless they still earn their place

Feature handlers should use `LibraryContext` directly for simple CRUD-style workflows. Repository interfaces and implementations should be removed if their only purpose is to bridge `Application` and `Infrastructure` projects.

Rationale: in a single-project vertical-slice monolith, simple handlers plus EF Core are easier to read than handler -> port -> repository -> DbContext for this codebase.

Alternatives considered:

- Keep `ILibraryRepository` and `IBookRepository`: less code movement, but preserves the dependency indirection the consolidation is meant to remove.
- Introduce query/command-specific ports per slice: useful in larger systems, but too much abstraction here.

### Decision 3: Keep EF Core configuration centralized, not every query

Centralize `LibraryContext`, migrations, provider setup, and database migration startup behavior under `Data` or composition code. Allow feature handlers to perform straightforward EF queries and commands through `LibraryContext`.

Rationale: this keeps provider setup and lifecycle behavior in one place while avoiding artificial repositories for simple data access.

Alternatives considered:

- Put every query in `Data` services: recreates a horizontal data layer.
- Put provider configuration inside feature folders: increases duplication and risk.

### Decision 4: Keep controllers for compatibility, not endpoint rewrite

Keep the existing controller routes and rewire namespaces/imports to the consolidated slices. A later change can explore minimal APIs or endpoint-per-slice if desired.

Rationale: controllers are not the main source of pain; project count and cross-project indirection are. Keeping controllers reduces behavior risk.

Alternatives considered:

- Move to minimal APIs: cleaner vertical locality, but route rewrite risk and more scope.
- Put endpoint classes inside each slice: valid future direction, but not needed for this consolidation.

### Decision 5: Move JWT into `Security` without over-abstracting it

Move JWT settings and token generation into the main project's `Security` folder. Prefer a concrete service unless tests or future auth changes need an interface.

Rationale: the prior `ITokenService` abstraction mostly existed to keep JWT packages out of Application. Once the runtime is one project, the abstraction is optional.

Alternatives considered:

- Keep `ITokenService`: lower churn, but keeps legacy architecture vocabulary.
- Inline token creation into login handler: shortest path, but mixes security details into the workflow.

### Decision 6: Keep namespace cleanup deliberate

Use namespaces rooted at `HackerRank1.Api` after consolidation. Remove old `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure` namespaces once files move.

Rationale: stale namespaces hide the fact that runtime code now lives in one project and make navigation confusing.

Alternatives considered:

- Preserve old namespaces to reduce edits: compiles, but defeats readability.

## Risks / Trade-offs

- [Risk] Folder boundaries are not compile-time boundaries. -> Mitigation: keep boundaries simple, visible, and reviewed; avoid adding tooling until the codebase needs it.
- [Risk] Moving EF migrations can break migration discovery. -> Mitigation: move context and migrations together, then verify startup migration and integration tests.
- [Risk] Direct EF usage in handlers can grow messy if workflows become complex. -> Mitigation: keep direct EF for simple slices; extract helper/query services only when a slice becomes hard to read.
- [Risk] Namespace and project-reference cleanup can break tests. -> Mitigation: update test references after runtime consolidation and run both integration test projects.
- [Risk] Two active architecture changes can conflict during archive. -> Mitigation: decide archive order before final archive; if the earlier vertical-slice change is archived first, revalidate this change and update any delta conflicts before archiving it.
- [Risk] Consolidating packages into the API project increases available dependencies everywhere. -> Mitigation: rely on folder conventions and code review rather than artificial runtime projects for this small system.

## Migration Plan

1. Establish a clean baseline with build and both integration test projects.
2. Add required EF Core, Npgsql, JWT, and design-time package references to `HackerRank1.Api`.
3. Move Domain models into `HackerRank1.Api/Domain` and update namespaces.
4. Move shared common types into `HackerRank1.Api/Common`.
5. Move feature slices into `HackerRank1.Api/Features` and update controller imports.
6. Move `LibraryContext`, migrations, and persistence setup into `HackerRank1.Api/Data`.
7. Replace repository/port usage in feature handlers with direct `LibraryContext` access where it keeps the slice simpler.
8. Move JWT settings/token generation into `HackerRank1.Api/Security` and update login wiring.
9. Remove runtime project references to `Application`, `Domain`, and `Infrastructure` from `HackerRank1.Api`.
10. Update test project references/imports to reference only `HackerRank1.Api` plus test packages.
11. Remove `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure` from the solution after no code depends on them.
12. Run build, solution tests, the duplicate integration test project, and OpenSpec validation.

Rollback strategy: keep the old projects until the single `HackerRank1.Api` project builds and tests pass. If consolidation fails, restore project references and move the failing slice back before deleting old projects.
