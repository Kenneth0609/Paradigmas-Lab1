## Purpose

Defines the architectural contract for the application so its single-project vertical-slice structure remains clear, testable, and extensible as features are added.

## Requirements

### Requirement: Single Project Organization Is Explicit
The system SHALL organize the runtime application as a single main web/API project with explicit folders for feature slices, data access, domain models, security, and shared common behavior.

#### Scenario: Runtime project structure is reviewed
- **WHEN** the runtime application structure is inspected
- **THEN** supported library, book, and authentication workflows SHALL be discoverable under feature-oriented folders
- **AND** data access, domain models, security implementation, migrations, and shared common behavior SHALL be discoverable under clearly named non-feature folders
- **AND** separate runtime projects for application, domain, and infrastructure concerns SHALL NOT be required to understand or modify a supported workflow

#### Scenario: New workflow is added
- **WHEN** a new supported workflow is added
- **THEN** its endpoint binding, request/response contracts, workflow logic, and workflow-specific persistence behavior SHALL be colocated in or near the corresponding feature slice
- **AND** shared code SHALL be introduced only when multiple slices need the same behavior

### Requirement: Layer Responsibilities Are Explicit
The system SHALL maintain single-project vertical-slice responsibilities for API delivery, feature workflows, domain rules, data access, and infrastructure-oriented concerns.

#### Scenario: HTTP request enters the system
- **WHEN** an external client sends a request to a supported endpoint
- **THEN** the API delivery code SHALL handle routing, request binding, authentication/authorization decisions, and HTTP response mapping
- **AND** the API delivery code SHALL delegate to the relevant feature slice rather than broad cross-feature services

#### Scenario: Business workflow needs persisted data
- **WHEN** a feature workflow needs to read or mutate stored library data
- **THEN** it SHALL use the single project's data access boundary or a slice-local persistence path
- **AND** database-provider setup, migration ownership, and persistence lifecycle configuration SHALL remain outside endpoint binding code

#### Scenario: Domain rules are evaluated
- **WHEN** core library or book rules are evaluated
- **THEN** domain model code SHALL contain the relevant entities and rule-oriented behavior without depending on HTTP routing, response mapping, or database-provider configuration

### Requirement: Dependency Direction Is Preserved
The system SHALL keep dependencies simple and local so feature workflows are not forced through unnecessary project references or broad horizontal services.

#### Scenario: Architecture dependencies are reviewed
- **WHEN** the project and namespace dependencies are inspected
- **THEN** the runtime application SHALL be buildable as a single main web/API project
- **AND** feature slices MAY depend on domain models, shared common behavior, data access, and security abstractions or services available inside the main project
- **AND** domain model code MUST NOT depend on feature slices, HTTP controllers/endpoints, EF Core configuration, ASP.NET Core response mapping, JWT framework packages, or database-provider configuration
- **AND** cross-slice dependencies MUST be avoided unless they go through an explicitly shared common boundary

### Requirement: API Boundaries Use Stable Contracts
The system SHALL expose stable request and response contracts at HTTP boundaries while allowing those contracts to live with their corresponding feature slices.

#### Scenario: Client submits library or book data
- **WHEN** a client submits JSON payloads for library or book workflows
- **THEN** the API SHALL bind the payload to an API-facing or feature-slice-facing contract
- **AND** persistence lifecycle details, database connection details, migration details, and provider configuration SHALL NOT be required from the client

#### Scenario: Stored models change internally
- **WHEN** internal persistence models, folder organization, or infrastructure-oriented implementations change without a required API behavior change
- **THEN** existing supported client payloads and route semantics SHALL remain compatible

### Requirement: Service Outcomes Drive HTTP Responses
The system SHALL represent feature workflow outcomes clearly enough for API delivery code to map success, validation failure, missing resources, and authorization failure to consistent HTTP responses.

#### Scenario: Requested resource does not exist
- **WHEN** an operation targets a missing library or book resource
- **THEN** the feature workflow SHALL report a missing-resource outcome
- **AND** the API delivery code SHALL translate that outcome to the appropriate not-found HTTP response

#### Scenario: Operation succeeds
- **WHEN** an operation completes successfully
- **THEN** the feature workflow SHALL report a successful outcome with any required result data
- **AND** the API delivery code SHALL translate that outcome to the documented success HTTP response

### Requirement: Persistence Configuration Is Isolated
The system SHALL keep database-provider configuration, migrations, and persistence lifecycle behavior in the single project's data/composition boundary rather than scattering configuration across feature workflows.

#### Scenario: Runtime persistence provider is configured
- **WHEN** the application starts with a configured database connection
- **THEN** database-provider setup SHALL be performed from the main project's composition root or data registration boundary
- **AND** endpoint handlers and feature workflows SHALL NOT configure database providers directly

#### Scenario: Test persistence provider is configured
- **WHEN** integration tests replace the runtime database provider
- **THEN** tests SHALL be able to substitute the data access setup without changing API route handlers or feature workflow code

### Requirement: Existing API Behavior Remains Compatible
The system SHALL preserve currently supported library, book, and authentication route semantics while consolidating the runtime architecture to a single-project vertical-slice monolith.

#### Scenario: Existing client calls a supported route
- **WHEN** a client calls an existing supported library, book, or authentication route with equivalent input
- **THEN** the route path, method, authentication expectation, request fields, response fields, and status-code semantics SHALL remain compatible unless a later accepted specification explicitly changes them

#### Scenario: Existing integration behavior is exercised
- **WHEN** the integration test suite exercises supported library and book workflows
- **THEN** the consolidation SHALL preserve the tested behavior while changing internal project layout, namespaces, and dependency wiring
