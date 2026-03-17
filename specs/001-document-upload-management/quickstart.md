# Quickstart: Document Upload and Management

## Prerequisites

- .NET 8.0 SDK installed
- SQL Server LocalDB available (default for ContosoDashboard)
- This repository cloned and branch `001-document-upload-management`
  checked out

## Run the Application

1. Open a terminal at the repository root.
2. Navigate to the ContosoDashboard project:
   - `cd ContosoDashboard`
3. Run the app:
   - `dotnet run`
4. Open the browser at the URL shown in the console (e.g.
   `https://localhost:xxxx`).
5. Log in using one of the mock users from the README
   (e.g. `admin@contoso.com`).

## Feature Walkthrough (Once Implemented)

1. **Upload a Document**
   - Navigate to the new **Documents** page from the navigation menu.
   - Choose **Upload Document**.
   - Select a supported file under 25 MB.
   - Enter a title, choose a category, and (optionally) description,
   - project, and tags.
   - Submit and confirm the document appears in **My Documents**.

2. **Browse and Search**
   - From **My Documents**, sort by upload date and category.
   - Filter by category and, if applicable, by project.
   - Use search to find the document by title or tag.

3. **Share a Document**
   - From **My Documents**, choose a document you own.
   - Select **Share**, pick individual recipients or a project team,
   - and confirm.
   - Log in as a different user to verify the document appears in
   - **Shared with Me** and that a notification was created.

4. **Project and Task Integration**
   - Open a project details page and verify its documents appear in
   - the project documents section.
   - Open a task and attach a document, then confirm it appears in the
   - task and project views.

5. **Audit and Reporting**
   - Perform several uploads, downloads, shares, and deletions.
   - As an administrator, open the document activity/reporting view
   - to confirm that the actions are reflected in the summary metrics.

## Development Notes

- All file I/O must go through `IFileStorageService` to preserve
  offline-first behavior and future Azure migration.
- Document metadata and activity records should be added to
  `ApplicationDbContext` and use integer keys, consistent with
  existing entities.
- Authorization checks for document access should mirror the
  patterns in `TaskService` and `ProjectService` (IDOR protection,
  project membership checks, role-based rules).
- Use the acceptance scenarios in the feature spec as the primary
  guide for manual testing during development.
