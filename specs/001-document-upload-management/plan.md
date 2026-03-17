# Implementation Plan: Document Upload and Management

**Branch**: `001-document-upload-management` | **Date**: 2026-03-17 | **Spec**: `specs/001-document-upload-management/spec.md`
**Input**: Feature specification from `specs/001-document-upload-management/spec.md`

## Summary

Implement document upload, organization, sharing, and auditing inside
the existing ContosoDashboard Blazor Server application. Authenticated
users will upload supported files with metadata, browse and search
their own and project documents, share documents with project teams
and individuals, and administrators will review document activity
patterns. File binaries will be stored on the local filesystem behind
an `IFileStorageService` abstraction, while document metadata and
activity are stored in the existing SQL Server LocalDB database. The
design remains offline‑first and training‑only, with a clear path to
future Azure storage and malware scanning via pluggable interfaces.

## Technical Context

**Language/Version**: C# 12 / .NET 8.0 (ASP.NET Core 8.0, Blazor Server)  
**Primary Dependencies**: ASP.NET Core 8.0 Blazor Server, Entity Framework Core, SQL Server LocalDB, existing ContosoDashboard services and models  
**Storage**: SQL Server LocalDB for document metadata and activity logs; local filesystem storage for document binaries behind an `IFileStorageService` abstraction  
**Testing**: Manual and exploratory testing guided by user stories and acceptance scenarios; optional targeted automated tests for `DocumentService` and related services may be added using the existing .NET test tooling but are not required for this training iteration  
**Target Platform**: Developer workstations running ContosoDashboard as a Blazor Server app on .NET 8.0 with SQL Server LocalDB (offline‑capable training environments)  
**Project Type**: Single ASP.NET Core Blazor Server application (`ContosoDashboard` project)  
**Performance Goals**: Document list and search operations complete within 2 seconds for up to 500 accessible documents; preview loads within 3 seconds for supported types; uploads of files up to 25 MB complete within 30 seconds on typical lab networks  
**Constraints**: Offline‑first (no mandatory cloud dependencies), training‑only (no real customer data or secrets), integer document IDs, textual category values, pluggable file safety checks, reuse of existing mock authentication and authorization patterns  
**Scale/Scope**: Tens of users and up to a few hundred documents per environment; scope limited to document entities, views, and integrations with existing dashboard, project, task, and notification surfaces without architectural rewrites

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Spec‑First Features (Principle 1)**: This plan is driven by
  `specs/001-document-upload-management/spec.md`, which defines
  prioritized user stories, functional requirements, edge cases, and
  measurable success criteria.
- **Story‑Centric Delivery (Principle 2)**: The feature is decomposed
  into independently testable user stories (upload/organize, browse
  and search, sharing, project/task integration, auditing). Phase 2
  tasks (in `tasks.md`) will be grouped by story so each slice can be
  delivered and demonstrated independently.
- **Testable Scenarios (Principle 3)**: Each story in the spec has
  clear acceptance scenarios and independent test descriptions. This
  plan assumes manual execution of those scenarios as the primary
  validation mechanism for this training feature.
- **Offline‑First Infrastructure (Principle 4)**: All file storage is
  implemented via `IFileStorageService` with a local filesystem
  implementation for training. No new mandatory cloud services or
  external network calls are introduced. Future Azure storage and
  malware scanning are accounted for via pluggable abstractions only.
- **Training‑Safe Scope & Simplicity (Principle 5)**: The feature is
  designed for fictional training data, avoids handling real PII or
  production deployment guidance, and chooses simple, didactic
  patterns consistent with the existing ContosoDashboard
  architecture.

**Gate Result (pre‑design):** All core principles and additional
constraints are satisfied with no intentional violations. The
Complexity Tracking section remains empty; any new complexity
introduced during design will be documented there if it conflicts
with the constitution.

As part of the migration path for malware scanning, this plan assumes
that any future production-style deployment MAY integrate with Azure
Functions and Azure Queue Storage for asynchronous virus scanning,
while the ContosoDashboard training build continues to use a local,
simulated safety check implementation.

## Project Structure

### Documentation (this feature)

```text
specs/001-document-upload-management/
├── spec.md              # Feature specification (user stories, requirements)
├── plan.md              # This file (/speckit.plan output)
├── research.md          # Phase 0 output (/speckit.plan output)
├── data-model.md        # Phase 1 output (/speckit.plan output)
├── quickstart.md        # Phase 1 output (/speckit.plan output)
├── contracts/           # Phase 1 output (/speckit.plan output)
└── tasks.md             # Phase 2 output (/speckit.tasks output - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
ContosoDashboard/
├── Data/
│   └── ApplicationDbContext.cs       # EF Core context (will add Document* entities)
├── Models/
│   ├── User.cs
│   ├── Project.cs
│   ├── TaskItem.cs
│   └── Document*.cs                  # NEW: Document, DocumentSharing, DocumentActivity, DocumentTag
├── Services/
│   ├── UserService.cs
│   ├── ProjectService.cs
│   ├── TaskService.cs
│   ├── NotificationService.cs
│   └── DocumentService.cs           # NEW: document upload, access, sharing, activity
├── Pages/
│   ├── Index.razor                  # Dashboard (will add Recent Documents widget)
│   ├── Projects.razor               # Project list
│   ├── ProjectDetails.razor         # Will surface project documents
│   ├── Tasks.razor                  # Will surface task documents/attachments
│   └── Documents.razor             # NEW: My Documents, Shared with Me views
├── Shared/
│   ├── MainLayout.razor
│   └── NavMenu.razor                # Will add navigation link to Documents
├── wwwroot/
│   └── css/site.css                 # May add minor styling for document lists
├── Program.cs
└── appsettings*.json                # No changes required beyond existing LocalDB config
```

**Structure Decision**: Extend the existing single `ContosoDashboard`
Blazor Server project with new document‑specific models, services, and
pages under the established folders. No new projects or top‑level
applications are introduced; all functionality is integrated into the
current app structure to keep the training architecture simple and
aligned with the constitution.

## Background Virus Scanning Architecture (Future Azure Integration)

This section describes how the pluggable safety check defined in the
spec can be implemented in a future Azure-backed deployment. It does
not change the requirement that the training build remains
offline‑first and cloud-optional.

**High-level flow (production-style deployment)**

1. **Upload completes in ContosoDashboard**
   - User uploads a document via Blazor.
   - The app validates size and type, saves the file via
     `IFileStorageService`, and creates the `Document` record in
     SQL Server LocalDB (or Azure SQL in a cloud migration).
2. **Enqueue scan request**
   - After successful upload, the app enqueues a message to Azure
     Queue Storage (e.g. `documentscan-requests`) containing the
     document identifier, storage key/path, MIME type, and uploader
     information.
3. **Azure Function (Queue trigger)**
   - An Azure Function with a Queue Storage trigger listens on the
     scan queue.
   - For each message, the function fetches the file from storage,
     runs the configured malware/virus scanning engine, and records
     the result (e.g. clean, suspicious, blocked) back to the
     database or a related `DocumentActivity` entry.
4. **Post-scan actions**
   - If the file is clean, the document remains available as normal.
   - If the scan detects a problem, the function can mark the
     document as blocked, prevent future downloads/previews, and
     optionally notify administrators via the existing notification
     mechanisms.
5. **Training build behavior**
   - In the ContosoDashboard training environment, the same
     abstraction is wired to a local, simulated checker that performs
     lightweight validation (e.g. type/extension checks) without
     requiring Azure resources, while preserving the overall
     asynchronous pattern for teaching purposes.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
