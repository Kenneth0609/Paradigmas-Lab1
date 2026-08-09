## ADDED Requirements

### Requirement: Slice Boundaries Are Cohesive
The system SHALL organize feature behavior into cohesive vertical slices that keep each supported workflow understandable, independently changeable, and minimally coupled to unrelated workflows.

#### Scenario: Feature workflow is added or changed
- **WHEN** a supported feature workflow is added or changed
- **THEN** request/response contracts, validation decisions, orchestration logic, result contracts, and persistence access for that workflow SHALL be discoverable from the corresponding feature slice or an explicitly shared cross-cutting boundary
- **AND** unrelated feature slices SHALL NOT need changes unless their public behavior or a deliberately shared contract is affected

#### Scenario: Shared behavior is introduced
- **WHEN** behavior is needed by multiple feature slices
- **THEN** the system SHALL place that behavior behind an explicit shared abstraction or shared component
- **AND** the shared behavior SHALL remain independent of HTTP routing, database-provider configuration, and framework-specific persistence details unless it is itself an infrastructure adapter

## MODIFIED Requirements

### Requirement: Layer Responsibilities Are Explicit
The system SHALL maintain Vertical Slice Architecture responsibilities for API delivery, feature workflows, domain rules, and infrastructure adapters.

#### Scenario: HTTP request enters the system
- **WHEN** an external client sends a request to a supported endpoint
- **THEN** the API delivery boundary SHALL handle routing, request binding, authentication/authorization decisions, and HTTP response mapping
- **AND** the API delivery boundary SHALL delegate to the relevant feature slice or application boundary rather than persistence or framework-specific infrastructure directly

#### Scenario: Business workflow needs persisted data
- **WHEN** a feature workflow needs to read or mutate stored library data
- **THEN** it SHALL depend on feature-owned or Application-owned abstractions for persistence access
- **AND** infrastructure implementations SHALL fulfill those abstractions outside the feature workflow core

#### Scenario: Domain rules are evaluated
- **WHEN** core library or book rules are evaluated
- **THEN** the Domain layer SHALL contain the relevant entities and rule-oriented behavior without depending on API delivery, feature orchestration, persistence, or framework packages

### Requirement: Dependency Direction Is Preserved
The system SHALL keep dependencies arranged so feature workflows and domain rules are not controlled by delivery, persistence, or framework details.

#### Scenario: Architecture dependencies are reviewed
- **WHEN** the project dependencies are inspected
- **THEN** API delivery code MAY depend on Application feature slices and Infrastructure for composition
- **AND** Infrastructure MAY depend on Application abstractions and Domain entities
- **AND** Application feature slices MAY depend on Domain
- **AND** Domain MUST NOT depend on Application, Infrastructure, API delivery, EF Core, ASP.NET Core, JWT framework packages, or database-provider packages
- **AND** Application feature slices MUST NOT depend on Infrastructure, API delivery, EF Core, ASP.NET Core MVC, or database-provider packages

### Requirement: API Boundaries Use Stable Contracts
The system SHALL expose stable request and response contracts at HTTP boundaries while mapping them to feature-slice contracts or application workflow contracts.

#### Scenario: Client submits library or book data
- **WHEN** a client submits JSON payloads for library or book workflows
- **THEN** the API SHALL bind the payload to an API-facing or feature-slice-facing contract
- **AND** persistence-only relationships, database lifecycle details, and infrastructure implementation details SHALL NOT be required from the client

#### Scenario: Stored models change internally
- **WHEN** internal persistence models, feature-slice organization, or infrastructure implementations change without a required API behavior change
- **THEN** existing supported client payloads and route semantics SHALL remain compatible

### Requirement: Service Outcomes Drive HTTP Responses
The system SHALL represent feature workflow outcomes clearly enough for API delivery code to map success, validation failure, missing resources, and authorization failure to consistent HTTP responses.

#### Scenario: Requested resource does not exist
- **WHEN** an operation targets a missing library or book resource
- **THEN** the feature workflow SHALL report a missing-resource outcome
- **AND** the API delivery boundary SHALL translate that outcome to the appropriate not-found HTTP response

#### Scenario: Operation succeeds
- **WHEN** an operation completes successfully
- **THEN** the feature workflow SHALL report a successful outcome with any required result data
- **AND** the API delivery boundary SHALL translate that outcome to the documented success HTTP response

### Requirement: Persistence Configuration Is Isolated
The system SHALL keep database-provider configuration, migrations, persistence lifecycle behavior, and infrastructure adapter implementations outside feature workflow logic.

#### Scenario: Runtime persistence provider is configured
- **WHEN** the application starts with a configured database connection
- **THEN** database-provider setup SHALL be performed by Infrastructure registration invoked from the composition root
- **AND** API endpoint handlers and feature workflows SHALL NOT configure database providers directly

#### Scenario: Test persistence provider is configured
- **WHEN** integration tests replace the runtime database provider
- **THEN** tests SHALL be able to substitute Infrastructure persistence setup without changing API route handlers or feature workflow code

### Requirement: Existing API Behavior Remains Compatible
The system SHALL preserve currently supported library, book, and authentication route semantics while migrating internal architecture to Vertical Slice Architecture.

#### Scenario: Existing client calls a supported route
- **WHEN** a client calls an existing supported library, book, or authentication route with equivalent input
- **THEN** the route path, method, authentication expectation, request fields, response fields, and status-code semantics SHALL remain compatible unless a later accepted specification explicitly changes them

#### Scenario: Existing integration behavior is exercised
- **WHEN** the integration test suite exercises supported library and book workflows
- **THEN** the migration SHALL preserve the tested behavior while changing internal organization and adapters
