# Data Model: Document Upload and Management

## Entities

### Document

Represents a stored file and its metadata.

- **DocumentId** (int, PK)
- **Title** (string, required, max length e.g. 200)
- **Description** (string, optional, max length e.g. 2000)
- **Category** (string, required; text values such as "Project Documents", "Personal Files", "Team Resources", etc.)
- **FileName** (string, required; original file name as uploaded)
- **FilePath** (string, required; relative path or key used by `IFileStorageService`)
- **FileSizeBytes** (long, required)
- **FileType** (string, required; MIME type, up to 255 characters)
- **UploadDateUtc** (DateTime, required)
- **UploadedByUserId** (int, FK → User)
- **ProjectId** (int?, optional FK → Project; null when personal)
- **TaskId** (int?, optional FK → TaskItem; for documents attached from tasks)
- **IsDeleted** (bool, default false; used to prevent accidental access after delete while keeping audit history)

**Relationships**:

- Many Documents belong to one User (UploadedByUser).
- A Document may optionally belong to one Project.
- A Document may optionally be associated with one TaskItem.
- Document participates in many-to-many relationships with Users and
- teams via DocumentSharing.

### DocumentSharing

Represents sharing of a document with a specific user or project team.

- **DocumentSharingId** (int, PK)
- **DocumentId** (int, FK → Document)
- **UserId** (int?, FK → User; non-null when shared directly to a user)
- **ProjectId** (int?, FK → Project; non-null when shared to the entire project team)
- **SharedByUserId** (int, FK → User; who initiated the share)
- **SharedDateUtc** (DateTime, required)

**Rules**:

- Either UserId or ProjectId MUST be non-null, but not both.
- Project-based sharing is interpreted as sharing to the project
- manager and all project members at the time of access.

### DocumentActivity

Audit log of document-related actions.

- **DocumentActivityId** (int, PK)
- **DocumentId** (int, FK → Document)
- **UserId** (int, FK → User)
- **ActionType** (string, required; e.g. "Upload", "Download", "Delete", "Share", "Preview")
- **OccurredAtUtc** (DateTime, required)
- **MetadataJson** (string, optional; serialized context details such as target project, share scope)

### DocumentTag

Tag values applied to documents for search and organization.

- **DocumentTagId** (int, PK)
- **DocumentId** (int, FK → Document)
- **TagValue** (string, required, max length e.g. 100)

**Notes**:

- Many tags can be associated with a single document.
- Tags may be reused across many documents (de-duplication is a
- possible optimization but not required for this feature).

## Relationships to Existing Entities

- **User**
  - One User can upload many Documents (UploadedByUser).
  - One User can perform many DocumentActivity entries.
  - One User can share many documents via DocumentSharing (SharedByUser).

- **Project**
  - One Project can have many Documents (project documents and task-attached documents).
  - One Project can have many DocumentSharing entries when documents are shared to the project team.

- **TaskItem**
  - One TaskItem can have many Documents associated as attachments.
  - Documents attached to a TaskItem inherit the TaskItem's ProjectId for
  - project-level document views.

## Indexing and Performance

- Index on `Document.UploadedByUserId` for "My Documents" queries.
- Index on `(Document.ProjectId, Document.UploadDateUtc)` for project
- document lists.
- Index on `Document.Title`, `Document.Category`, and `DocumentTag.TagValue`
- to support search (implementation may use simple `LIKE` queries within
- the training context).
- Index on `(DocumentActivity.DocumentId, DocumentActivity.OccurredAtUtc)`
- to support activity reporting.
