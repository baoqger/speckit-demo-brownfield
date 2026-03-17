namespace ContosoDashboard.Services;

public interface IDocumentSafetyChecker
{
    Task<bool> IsSafeAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
}

public class DocumentSafetyService : IDocumentSafetyChecker
{
    private static readonly string[] AllowedExtensions =
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
        ".txt", ".csv", ".jpg", ".jpeg", ".png", ".gif"
    };

    public Task<bool> IsSafeAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        if (fileStream == null) throw new ArgumentNullException(nameof(fileStream));
        if (fileName == null) throw new ArgumentNullException(nameof(fileName));

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        // Training implementation: simple extension-based check.
        // A real implementation can plug in a malware scanning engine
        // behind the same interface.
        var isAllowed = AllowedExtensions.Contains(extension);
        return Task.FromResult(isAllowed);
    }
}
