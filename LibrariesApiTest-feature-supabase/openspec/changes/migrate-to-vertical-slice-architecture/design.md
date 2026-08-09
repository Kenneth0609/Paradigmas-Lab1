## Context

See `proposal.md` for motivation. The current solution is already separated into `Api`, `Application`, `Domain`, and `Infrastructure` projects. The main coupling pressure is not project dependency direction; it is that feature behavior is grouped into broad technical services such as library, book, and authentication services.

Current shape:

```text
HTTP endpoint
    -> Controller
        -> broad Application service
            -> shared repository abstraction
                -> Infrastructure repository
                    -> EF Core DbContext
```

Target shape:

```text
HTTP endpoint
    -> thin delivery adapter
        -> feature slice handler
            -> slice/shared port
                -> Infrastructure adapter
                    -> EF Core DbContext
```

The migration should preserve the existing API contract and keep the current dependency isolation from EF Core, PostgreSQL, ASP.NET Core MVC, and JWT framework details.

## Goals / Non-Goals

**Goals:**

- Make each supported workflow discoverable as a vertical feature slice.
- Keep controllers thin and focused on HTTP binding, auth decisions, and response mapping.
- Replace broad application services with operation-focused handlers or slice entry points.
- Keep infrastructure adapters outside feature workflow logic.
- Preserve current route paths, JSON field names, response bodies, and status codes.
- Use small compileable migration checkpoints by moving one feature area at a time.

**Non-Goals:**

- Do not introduce MediatR, CQRS frameworks, endpoint frameworks, or validation libraries as part of this migration.
- Do not redesign public routes or version the API.
- Do not replace PostgreSQL/Supabase persistence or EF Core migrations.
- Do not redesign authentication storage; the existing hard-coded credential behavior remains compatible unless a later change replaces it.
- Do not force a rich domain model before actual domain rules exist.

## Decisions

### Decision 1: Keep physical projects, reorganize behavior inside Application

Keep the existing project boundaries and move use-case behavior into feature folders under Application, for example:

```text
HackerRank1.Application/
  Common/
  Features/
    Authentication/Login/
    Libraries/GetAll/
    Libraries/GetById/
    Libraries/Create/
    Libraries/Update/
    Libraries/Delete/
    Books/GetByLibrary/
    Books/Create/
```

Rationale: the current project references already protect dependency direction. A single-project vertical slice rewrite would create unnecessary churn and could weaken infrastructure isolation.

Alternatives considered:

- Collapse everything into the API project: more vertical by file locality, but would mix ASP.NET Core, EF Core, and workflow decisions too easily.
- Create one project per feature area: clear boundaries, but excessive ceremony for this small API.

### Decision 2: Use simple slice handlers instead of a mediator dependency

Each operation should expose a small handler-style entry point with a request contract and a result contract. Controllers call those handlers directly through dependency injection.

Example shape, not exact required names:

```text
Features/Libraries/Create/
  CreateLibraryRequest
  CreateLibraryResponse
  CreateLibraryHandler
```

Rationale: the codebase is small, and direct DI keeps behavior explicit without adding runtime dependencies or indirection.

Alternatives considered:

- MediatR-style requests/handlers: familiar for vertical slices, but adds a dependency and dispatch indirection not needed for the current scope.
- Keep `LibrariesService` and `BooksService`: lower churn, but preserves horizontal service grouping and weakens the vertical-slice objective.

### Decision 3: Treat each HTTP operation as the migration unit

Migrate one externally supported operation at a time and keep it passing before moving to the next. Suggested order:

1. Authentication login
2. Library reads
3. Library create/update/delete
4. Book reads
5. Book create

Rationale: route-level slices map cleanly to current integration tests and make rollback smaller if one operation regresses.

Alternatives considered:

- Migrate by old service class: easier mechanically, but less useful for validating the vertical-slice architecture.
- Big-bang move all services and DTOs: faster if perfect, but high-risk and hard to review.

### Decision 4: Keep shared abstractions only when they are genuinely shared

Keep `ServiceResult` or an equivalent workflow outcome type in a shared Application boundary because every HTTP workflow needs consistent result mapping. Persistence and token abstractions may remain shared initially, but new or changed operations should prefer slice-local ports when the dependency is specific to one workflow.

Rationale: Vertical Slice Architecture benefits from locality, but over-duplicating truly cross-cutting concerns makes the code harder to maintain.

Alternatives considered:

- Put every abstraction in `Application/Abstractions`: simple, but it recreates a horizontal layer by another name.
- Put every abstraction inside each slice: very local, but can duplicate stable concepts like result outcomes and token creation.

### Decision 5: Keep Infrastructure as adapter implementations

EF Core `LibraryContext`, migrations, PostgreSQL provider setup, repository/adapter implementations, and JWT implementation stay in Infrastructure. The API composition root wires feature handlers to ports and adapters.

Rationale: vertical slices should organize workflows, not give feature code permission to depend on database providers or security framework packages.

Alternatives considered:

- Put EF queries directly in Application feature handlers: fewer classes, but violates the existing architecture contract and makes tests depend on provider details.
- Move DbContext into each slice: too much duplication for a single small relational model.

### Decision 6: Preserve API compatibility through adapter mapping

Controllers may temporarily bind existing DTO shapes while slices are introduced. If contracts move into slice folders, JSON field names and response shapes must remain compatible.

Rationale: the architectural migration should not be observable to API clients.

Alternatives considered:

- Rename request/response fields to match new slice names: clearer internally, but externally breaking.
- Return domain entities directly from slices: less mapping, but leaks internal model choices.

## Risks / Trade-offs

- [Risk] The codebase could end up half-layered and half-sliced. -> Mitigation: migrate by operation and remove old service entry points only after all callers move.
- [Risk] Feature folders can become dumping grounds if shared code is copied blindly. -> Mitigation: keep shared code explicit and small, and only share behavior used by multiple slices.
- [Risk] DTO moves can accidentally change JSON compatibility. -> Mitigation: keep existing integration tests as the baseline and add/adjust tests around moved workflows before deleting old DTOs.
- [Risk] Direct controller-to-handler calls can create many DI registrations. -> Mitigation: prefer explicit registration during migration; consider convention registration later only if it becomes repetitive.
- [Risk] Repository abstractions may keep some horizontal structure. -> Mitigation: allow current shared repositories as a safe first step, then split toward slice-specific ports only where it improves locality.
- [Risk] Startup migration behavior and versioned secrets are architectural concerns but outside this migration. -> Mitigation: do not expand scope; capture those as separate changes if needed.

## Migration Plan

1. Establish the Application feature folder structure and shared common boundary.
2. Introduce handler-style slice entry points for one operation while keeping existing API behavior unchanged.
3. Rewire the corresponding controller action to call the slice handler.
4. Run focused integration tests for that operation and keep the solution compiling.
5. Repeat for remaining library, book, and login operations.
6. Remove obsolete broad application services and DTO locations after all callers have moved.
7. Review project references and package references to confirm Application and Domain remain infrastructure-free.
8. Run the full integration test suite and validate the OpenSpec change.

Rollback strategy: migrate in small checkpoints. If one operation regresses, restore that operation's controller delegation and slice wiring without reverting unrelated completed slices.
