using Microsoft.EntityFrameworkCore;
using ContosoDashboard.Data;
using ContosoDashboard.Models;

namespace ContosoDashboard.Services;

public interface IDocumentService
{
    Task<List<Document>> GetUserDocumentsAsync(int userId, CancellationToken cancellationToken = default);
    Task<Document> UploadDocumentAsync(
        int userId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        string title,
        string category,
        string? description,
        CancellationToken cancellationToken = default);
}

public class DocumentService : IDocumentService
{
    private const long MaxFileSizeBytes = 25 * 1024 * 1024; // 25 MB

    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly IDocumentSafetyChecker _documentSafetyChecker;

    public DocumentService(
        ApplicationDbContext context,
        IFileStorageService fileStorageService,
        IDocumentSafetyChecker documentSafetyChecker)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _documentSafetyChecker = documentSafetyChecker;
    }

    public async Task<List<Document>> GetUserDocumentsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Where(d => d.UploadedByUserId == userId && !d.IsDeleted)
            .OrderByDescending(d => d.UploadDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document> UploadDocumentAsync(
        int userId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        string title,
        string category,
        string? description,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            throw new InvalidOperationException("A valid user is required to upload documents.");
        }

        var user = await _context.Users.FindAsync(new object?[] { userId }, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException("The current user could not be found.");
        }

        if (fileStream == null)
        {
            throw new ArgumentNullException(nameof(fileStream));
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidOperationException("A file must be selected for upload.");
        }

        if (fileSize <= 0)
        {
            throw new InvalidOperationException("The selected file is empty. Please choose a non-empty file.");
        }

        if (fileSize > MaxFileSizeBytes)
        {
            throw new InvalidOperationException("The selected file is too large. Please upload a file up to 25 MB.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidOperationException("A document title is required.");
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new InvalidOperationException("A document category is required.");
        }

        // Save file via storage service
        var storageKey = await _fileStorageService.SaveFileAsync(fileStream, fileName, contentType, cancellationToken);

        // Run safety check using stored file
        await using (var storedStream = await _fileStorageService.GetFileAsync(storageKey, cancellationToken))
        {
            if (storedStream == null)
            {
                await _fileStorageService.DeleteFileAsync(storageKey, cancellationToken);
                throw new InvalidOperationException("The uploaded file could not be read from storage.");
            }

            var isSafe = await _documentSafetyChecker.IsSafeAsync(storedStream, fileName, contentType, cancellationToken);
            if (!isSafe)
            {
                await _fileStorageService.DeleteFileAsync(storageKey, cancellationToken);
                throw new InvalidOperationException("The selected file type is not allowed. Please upload a supported document or image file.");
            }
        }

        var document = new Document
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Category = category.Trim(),
            FileName = fileName,
            FilePath = storageKey,
            FileSizeBytes = fileSize,
            FileType = contentType,
            UploadDateUtc = DateTime.UtcNow,
            UploadedByUserId = userId,
            IsDeleted = false
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync(cancellationToken);

        return document;
    }
}
