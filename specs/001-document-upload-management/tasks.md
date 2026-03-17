# Tasks: Document Upload and Management

**Input**: Design documents from `/specs/001-document-upload-management/`
**Prerequisites**: plan.md (completed), spec.md (completed), research.md, data-model.md, contracts/

**Tests**: Validation is primarily via manual execution of the acceptance
scenarios in spec.md. Add automated tests only if explicitly required
for an exercise.

**Organization**: Tasks are grouped by user story to enable independent
implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Ensure the existing ContosoDashboard project is ready for the
feature and that documentation artifacts are in place.

- [x] T001 Verify ContosoDashboard builds and runs on .NET 8.0 using ContosoDashboard/ContosoDashboard.csproj

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure and data model that MUST be complete before
ANY user story can be implemented.

- [x] T002 Add Document, DocumentSharing, DocumentActivity, and DocumentTag entities to ContosoDashboard/Models/Document*.cs following specs/001-document-upload-management/data-model.md
- [x] T003 Update ContosoDashboard/Data/ApplicationDbContext.cs to add DbSet properties and relationships for new Document* entities, including useful indexes for uploads, project views, tags, and activity
- [x] T004 [P] Define IFileStorageService interface and LocalFileStorageService implementation in ContosoDashboard/Services/FileStorageService.cs using a GUID-based path pattern outside wwwroot
- [x] T005 [P] Introduce a pluggable document safety check abstraction (e.g., IDocumentSafetyChecker) and training implementation in ContosoDashboard/Services/DocumentSafetyService.cs
- [x] T006 Register IFileStorageService, IDocumentSafetyChecker, and any new services in ContosoDashboard/Program.cs dependency injection configuration
- [x] T007 Ensure database creation/upgrade works with new entities by running ContosoDashboard with a fresh SQL Server LocalDB database and verifying schema from ContosoDashboard/Data/ApplicationDbContext.cs

**Checkpoint**: Foundation ready – user story implementation can now begin in
parallel.

---

## Phase 3: User Story 1 - Upload and Organize My Work Documents (Priority: P1) 🎯 MVP

**Goal**: Allow users to upload supported files with required metadata and see
them in a personal documents list.

**Independent Test**: A user can log in, upload a valid document with required
metadata, see progress and a success message, and verify that the document
appears in "My Documents" with correct details. Invalid uploads are rejected
with clear errors.

### Implementation for User Story 1

- [ ] T008 [P] [US1] Implement document upload workflow (validation, storage, metadata creation, safety check trigger) in ContosoDashboard/Services/DocumentService.cs
- [ ] T009 [P] [US1] Create My Documents page with upload form and list view in ContosoDashboard/Pages/Documents.razor using DocumentService
- [ ] T010 [US1] Add navigation entry for the Documents page in ContosoDashboard/Shared/NavMenu.razor
- [ ] T011 [US1] Implement upload progress and success/error messaging behavior in ContosoDashboard/Pages/Documents.razor according to spec acceptance scenarios

**Checkpoint**: User Story 1 fully functional – users can upload documents and
view them in a personal list.

---

## Phase 4: User Story 2 - Find and Browse My Documents (Priority: P1)

**Goal**: Allow users to browse, sort, filter, and search their own and
project-related documents.

**Independent Test**: A user with multiple documents can sort, filter, and
search to quickly find a target document without seeing any documents they are
not authorized to access.

### Implementation for User Story 2

- [ ] T012 [P] [US2] Extend DocumentService in ContosoDashboard/Services/DocumentService.cs with query methods for My Documents and project documents supporting sorting, filtering, and basic search
- [ ] T013 [P] [US2] Enhance ContosoDashboard/Pages/Documents.razor to support sorting by title, upload date, category, and size, and filtering by category, project, and date range
- [ ] T014 [US2] Implement keyword search (title, description, tags, uploader, project) in ContosoDashboard/Pages/Documents.razor and underlying DocumentService queries in ContosoDashboard/Services/DocumentService.cs
- [ ] T015 [US2] Add a project documents section to ContosoDashboard/Pages/ProjectDetails.razor wired to DocumentService project-document queries

**Checkpoint**: User Story 2 complete – users can effectively browse and search
their own and project documents within the performance targets.

---

## Phase 5: User Story 3 - Share Documents with Colleagues and Teams (Priority: P2)

**Goal**: Allow document owners to share documents with specific users or
entire project teams and for recipients to see shared documents.

**Independent Test**: A document owner can share a document with selected
users or a project team, recipients receive notifications and see the document
in "Shared with Me", and non-recipients cannot access it.

### Implementation for User Story 3

- [ ] T016 [P] [US3] Implement sharing operations in DocumentService (create DocumentSharing records, enforce rules) in ContosoDashboard/Services/DocumentService.cs
- [ ] T017 [P] [US3] Add share UI (dialog/modal) on My Documents list in ContosoDashboard/Pages/Documents.razor to select users or a project team
- [ ] T018 [US3] Integrate with NotificationService to create in-app notifications when documents are shared in ContosoDashboard/Services/DocumentService.cs and ContosoDashboard/Services/NotificationService.cs
- [ ] T019 [US3] Implement "Shared with Me" view and navigation within ContosoDashboard/Pages/Documents.razor using DocumentService queries

**Checkpoint**: User Story 3 complete – sharing and "Shared with Me" behaviors
work and respect authorization rules.

---

## Phase 6: User Story 4 - Use Documents in Project and Task Workflows (Priority: P2)

**Goal**: Integrate documents into existing project and task views so users can
attach and access documents in context.

**Independent Test**: A user can attach a document to a task or project and
see it from both the task view and the project documents view; project
participants see the correct set of documents.

### Implementation for User Story 4

- [ ] T020 [P] [US4] Add support in DocumentService for associating documents with tasks and projects in ContosoDashboard/Services/DocumentService.cs using TaskId and ProjectId
- [ ] T021 [P] [US4] Extend ContosoDashboard/Pages/Tasks.razor to allow uploading or attaching existing documents to a task using DocumentService
- [ ] T022 [US4] Ensure ContosoDashboard/Pages/ProjectDetails.razor includes documents attached via tasks as well as project-level documents, using DocumentService queries

**Checkpoint**: User Story 4 complete – documents are visible and manageable
from relevant project and task views.

---

## Phase 7: User Story 5 - Audit and Report on Document Activity (Priority: P3)

**Goal**: Provide administrators with visibility into document usage patterns,
including uploads, downloads, deletions, and sharing.

**Independent Test**: Administrators can view summary metrics and verify that
recent test actions appear correctly in activity reports.

### Implementation for User Story 5

- [ ] T023 [P] [US5] Implement creation of DocumentActivity entries for uploads, downloads, deletions, and shares in ContosoDashboard/Services/DocumentService.cs
- [ ] T024 [P] [US5] Add DocumentActivity queries and summary aggregation methods in ContosoDashboard/Services/DocumentService.cs for admin reporting
- [ ] T025 [US5] Create an admin-oriented document activity/reporting page in ContosoDashboard/Pages/DocumentActivity.razor that surfaces key metrics (most common types, most active uploaders, counts per action)

**Checkpoint**: User Story 5 complete – administrators can review document
usage patterns using the reporting view.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Cross-story improvements and cleanup.

- [ ] T026 [P] Review and refine document-related authorization checks across ContosoDashboard/Services/DocumentService.cs and any new pages to ensure no unauthorized access paths
- [ ] T027 [P] Apply consistent UI styling for document lists, filters, and actions in ContosoDashboard/Pages/Documents.razor and ContosoDashboard/wwwroot/css/site.css
- [ ] T028 Update documentation references in StakeholderDocs/document-upload-and-management-feature.md and specs/001-document-upload-management/quickstart.md to reflect final behavior

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies – can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion – BLOCKS all user stories.
- **User Stories (Phases 3–7)**: All depend on Foundational phase completion.
  - User Stories 1 and 2 (P1) should be implemented first to form the MVP.
  - User Stories 3 and 4 (P2) can follow in either order once P1 stories are stable.
  - User Story 5 (P3) can be added after core usage flows are working.
- **Polish (Phase 8)**: Depends on all desired user stories being complete.

### User Story Dependencies

- **User Story 1 (P1)**: Depends on Phase 2 foundational data model and services.
- **User Story 2 (P1)**: Depends on User Story 1 (upload) and foundational queries.
- **User Story 3 (P2)**: Depends on User Story 1 (documents exist) and foundational sharing model.
- **User Story 4 (P2)**: Depends on User Story 1 (documents) and existing project/task infrastructure.
- **User Story 5 (P3)**: Depends on at least User Story 1; benefits from additional stories for richer activity data but can be built once DocumentActivity is in place.

### Within Each User Story

- Implement or extend DocumentService operations before wiring Blazor pages.
- Wire UI elements (pages, nav) once underlying methods exist.
- Validate behavior by executing the acceptance scenarios in spec.md.

### Parallel Opportunities

- Foundation tasks marked [P] (T004, T005) can be implemented in parallel on
  different files.
- Within user stories, [P] tasks on different files (e.g., service vs page) can
  proceed in parallel once shared contracts are agreed.
- Different user stories can be developed in parallel by different team members
  after Phase 2 is complete, respecting dependencies noted above.

---

## Implementation Strategy

### MVP First (User Stories 1 and 2 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Implement Phase 3: User Story 1 (upload and My Documents).
4. Implement Phase 4: User Story 2 (browse, filter, search, project documents).
5. **STOP and VALIDATE**: Manually execute User Stories 1 and 2 acceptance
   scenarios and confirm performance targets for typical datasets.

### Incremental Delivery

1. Deliver MVP (User Stories 1 and 2).
2. Add User Story 3 (sharing and Shared with Me) and validate flows.
3. Add User Story 4 (project/task integration) and validate context usage.
4. Add User Story 5 (auditing and reporting) for administrators.
5. Apply Phase 8 polish and cross-cutting refinements.

### Parallel Team Strategy

- After foundational work, different developers can own different user stories:
  - Developer A: Upload + My Documents (US1).
  - Developer B: Browse/search + project documents (US2, US4).
  - Developer C: Sharing + Shared with Me + notifications (US3).
  - Developer D: Auditing/reporting (US5).
- Coordinate shared contracts (DocumentService methods, models) early to
  minimize merge conflicts.
