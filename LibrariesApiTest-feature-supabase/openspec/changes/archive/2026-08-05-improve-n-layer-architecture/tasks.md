## 1. Baseline And Boundaries

- [x] 1.1 Inventory current public routes, payload fields, authentication expectations, and integration-test expectations before refactoring.
- [x] 1.2 Identify which request/response shapes are API contracts and which types are persistence/domain models.
- [x] 1.3 Confirm current project reference direction and record any dependency that violates the intended API -> BusinessLogic -> DataAccess -> Entities layering.

## 2. API Contracts And Service Outcomes

- [x] 2.1 Define minimal API-facing request/response contracts for library, book, and authentication workflows without changing existing JSON field names intentionally.
- [x] 2.2 Define minimal service outcome contracts for success, missing resource, validation failure, and authorization failure where applicable.
- [x] 2.3 Update library, book, and authentication service interfaces so controllers can map explicit outcomes instead of guessing from nulls or exceptions.

## 3. Business Layer Refactor

- [x] 3.1 Move resource-existence decisions for library and book workflows into business services.
- [x] 3.2 Ensure business services perform persistence operations through the data-access boundary and do not depend on HTTP types or status codes.
- [x] 3.3 Keep EF Core usage centralized in business/data-access code and avoid introducing repositories unless directly needed by the refactor.

## 4. API Layer Refactor

- [x] 4.1 Refactor controllers to bind API-facing contracts instead of persistence entities for request bodies.
- [x] 4.2 Refactor controllers to call service methods and map service outcomes to HTTP responses consistently.
- [x] 4.3 Preserve existing route paths, HTTP methods, authentication expectations, and compatible response shapes unless existing tests require a documented correction.

## 5. Persistence Composition

- [x] 5.1 Centralize database-provider registration behind a data-access/composition helper used by application startup.
- [x] 5.2 Isolate startup migration behavior behind a single lifecycle path so runtime and integration tests can reason about it.
- [x] 5.3 Verify integration tests can still substitute the runtime persistence provider without editing controllers or business workflows.

## 6. Verification

- [x] 6.1 Run the relevant integration test project and resolve any regressions in route behavior or persistence substitution.
- [x] 6.2 Verify project references still preserve the intended dependency direction.
- [x] 6.3 Run `openspec validate improve-n-layer-architecture --strict` and resolve any planning/spec validation issues.
