# Research: Document Upload and Management

## Decision 1: Represent "teams" as project membership

- **Decision**: A "team" for document sharing is defined as the set of
  users associated with a specific project (project manager and
  project members).
- **Rationale**: Project membership already exists in ContosoDashboard
  and aligns with how work is organized in the app. Reusing it avoids
  introducing a new group management concept and keeps the feature
  simple for training.
- **Alternatives considered**:
  - **Department-based teams**: Would share documents with everyone in
    a department, potentially broader than intended for a single
    project and harder to control for specific workstreams.
  - **Custom document groups**: Would require new data models and UI
    for group management, increasing complexity without clear training
    benefit.

## Decision 2: Pluggable file safety checks with Azure integration path

- **Decision**: Implement a pluggable safety check abstraction for
  uploaded files; the training implementation uses a lightweight,
  simulated check, while future production-style deployments may plug
  in a real malware scanning engine behind the same interface, such
  as an Azure Function triggered by Azure Queue Storage messages
  created after uploads.
- **Rationale**: The repository is offline-first and training-only.
  Heavyweight malware engines add setup friction and external
  dependencies that conflict with the training goals. A simulated
  check is sufficient to teach safe patterns and highlight security
  considerations, while the abstraction keeps a path open for real
  scanning.
- **Alternatives considered**:
  - **Full malware engine in training**: Stronger security but
    requires additional tooling, configuration, and potentially cloud
    or OS-specific components, making the labs harder to run.
  - **No safety checks**: Simplest technically but sends the wrong
    message about secure file handling, and conflicts with the
    security-conscious goals of the training material.

## Decision 3: Local filesystem + IFileStorageService abstraction

- **Decision**: Store document binaries on the local filesystem using
  a GUID-based path pattern (e.g., `AppData/uploads/{userId}/{projectOrPersonal}/{guid}.ext`) behind an `IFileStorageService`
  abstraction.
- **Rationale**: This matches the stakeholder requirements and README
  guidance for offline-first training. It keeps implementation simple
  while demonstrating common industry patterns (interface-based
  storage abstraction, DI) and a clean migration path to Azure Blob
  Storage.
- **Alternatives considered**:
  - **Store files in the database**: Simplifies backup/restore but
    complicates EF Core models, increases database size, and is less
    realistic for large documents.
  - **Direct Azure Blob Storage**: Would better reflect cloud
    production scenarios but conflicts with the no-cloud, offline
    training constraint.

## Decision 4: Focus on manual scenario-based testing

- **Decision**: Validation for this feature will primarily rely on
  manually executing the acceptance scenarios defined in the spec
  (upload, browse/search, sharing, project/task integration, auditing)
  during training exercises.
- **Rationale**: The repository is intended for Spec-Driven
  Development training. Emphasizing scenario-driven manual validation
  keeps the focus on understanding behavior and security flows without
  requiring learners to set up or maintain a full automated test
  suite.
- **Alternatives considered**:
  - **Extensive automated test suite**: Valuable for production code
    but adds tooling complexity and may distract from the primary SDD
    learning goals in this context.
  - **Ad-hoc, undocumented testing**: Faster initially but conflicts
    with the Testable Scenarios principle and makes training outcomes
    harder to reproduce.
