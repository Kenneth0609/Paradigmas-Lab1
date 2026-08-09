## 1. Baseline And Project Setup

- [x] 1.1 Run the current build and both integration test projects to establish the baseline.
- [x] 1.2 Add required EF Core, Npgsql, JWT, and design-time package references to `HackerRank1.Api`.
- [x] 1.3 Confirm `HackerRank1.Api` can compile before moving runtime code out of the other projects.

## 2. Move Runtime Code Into The API Project

- [x] 2.1 Move domain models into `src/HackerRank1.Api/Domain` and update namespaces.
- [x] 2.2 Move shared common workflow types into `src/HackerRank1.Api/Common` and update namespaces.
- [x] 2.3 Move feature slices into `src/HackerRank1.Api/Features` and update controller imports.
- [x] 2.4 Move JWT settings and token generation into `src/HackerRank1.Api/Security` and update login wiring.
- [x] 2.5 Move `LibraryContext`, EF Core migrations, and persistence registration into `src/HackerRank1.Api/Data`.

## 3. Simplify Runtime Dependencies

- [x] 3.1 Replace repository and port usage in feature handlers with direct `LibraryContext` access where it keeps the slice simpler.
- [x] 3.2 Remove runtime repository interfaces and implementations that only existed for cross-project boundaries.
- [x] 3.3 Remove token-service abstraction if the concrete JWT service is sufficient after consolidation.
- [x] 3.4 Keep database-provider setup centralized in startup/composition or a data registration boundary.

## 4. Solution And Test Project Cleanup

- [x] 4.1 Remove `Application`, `Domain`, and `Infrastructure` project references from `HackerRank1.Api`.
- [x] 4.2 Update integration test project references to depend on `HackerRank1.Api` only for runtime code.
- [x] 4.3 Update test imports and fixtures for the consolidated namespaces.
- [x] 4.4 Remove `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure` from the solution after no files depend on them.
- [x] 4.5 Delete obsolete runtime project files and empty folders after successful build verification.

## 5. Compatibility Verification

- [x] 5.1 Verify library endpoints preserve existing routes, JSON fields, response bodies, and status codes.
- [x] 5.2 Verify book endpoints preserve existing routes, JSON fields, response bodies, and status codes.
- [x] 5.3 Verify login preserves `/login`, token response shape, and unauthorized behavior.
- [x] 5.4 Verify EF Core migration discovery still works with the moved context and migrations.

## 6. Final Validation

- [x] 6.1 Run `dotnet build "HackerRank1.sln"`.
- [x] 6.2 Run `dotnet test "HackerRank1.sln"`.
- [x] 6.3 Run the duplicate `IntegrationTest` project if it remains outside the solution.
- [x] 6.4 Search for stale `HackerRank1.Application`, `HackerRank1.Domain`, and `HackerRank1.Infrastructure` runtime namespaces.
- [x] 6.5 Run `openspec validate consolidate-to-single-project-vertical-slice --type change --strict`.
- [x] 6.6 Review archive sequencing with `migrate-to-vertical-slice-architecture` before archiving either architecture change.
