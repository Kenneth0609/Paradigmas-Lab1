## 1. Baseline And Structure

- [x] 1.1 Run the current build and integration tests to establish the pre-migration baseline.
- [x] 1.2 Create the Application feature folder structure for authentication, libraries, and books.
- [x] 1.3 Keep or move shared workflow primitives such as result outcomes into an explicit Application common boundary.
- [x] 1.4 Decide the concrete handler naming convention and apply it consistently before migrating the first slice.

## 2. Authentication Slice

- [x] 2.1 Create a login feature slice with request, response, and handler entry point.
- [x] 2.2 Move the existing login credential decision and token generation orchestration into the login slice.
- [x] 2.3 Wire the login endpoint to the login slice while preserving `/login` behavior and response shape.
- [x] 2.4 Verify successful and unauthorized login behavior still maps to the expected HTTP responses.

## 3. Library Slices

- [x] 3.1 Create a get-all-libraries slice and wire `GET /api/libraries` to it.
- [x] 3.2 Create a get-library-by-id slice and wire `GET /api/libraries/{libraryId}` to it.
- [x] 3.3 Create a create-library slice and wire `POST /api/libraries` to it.
- [x] 3.4 Create an update-library slice and wire `PUT /api/libraries/{libraryId}` to it.
- [x] 3.5 Create a delete-library slice and wire `DELETE /api/libraries/{libraryId}` to it.
- [x] 3.6 Verify library success and not-found behavior remains compatible with existing tests.

## 4. Book Slices

- [x] 4.1 Create a get-books-by-library slice and wire `GET /api/libraries/{libraryId}/books` to it.
- [x] 4.2 Create a create-book slice and wire `POST /api/libraries/{libraryId}/books` to it.
- [x] 4.3 Preserve the existing missing-library outcome for book workflows.
- [x] 4.4 Verify book creation, empty-library reads, populated-library reads, and missing-library behavior remain compatible with existing tests.

## 5. Infrastructure And Dependency Wiring

- [x] 5.1 Register slice handlers explicitly in dependency injection without introducing a mediator dependency.
- [x] 5.2 Keep EF Core context, migrations, PostgreSQL setup, and JWT implementation in Infrastructure.
- [x] 5.3 Keep feature workflow code free of EF Core, ASP.NET Core MVC, JWT framework, and database-provider package references.
- [x] 5.4 Confirm Infrastructure fulfills all persistence and token ports used by migrated slices.

## 6. Cleanup And Validation

- [x] 6.1 Remove obsolete broad application services after all controller actions no longer depend on them.
- [x] 6.2 Remove or relocate old DTOs only after confirming JSON field names and response shapes remain unchanged.
- [x] 6.3 Review project references to confirm dependency direction still matches the architecture spec.
- [x] 6.4 Run the full integration test suite.
- [x] 6.5 Run `openspec validate migrate-to-vertical-slice-architecture --type change --strict` and address any planning or spec validation issues.
