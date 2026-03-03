namespace YoutubeDownloader.Models;

/// <summary>
/// Result of a download operation.
/// </summary>
public record DownloadResult(
    bool Success,
    string? FilePath = null,
    string? ErrorMessage = null,
    string? ActualQuality = null
)
{
    public static DownloadResult Successful(string filePath, string quality) =>
        new(true, filePath, null, quality);

    public static DownloadResult Failed(string errorMessage) =>
        new(false, null, errorMessage, null);
}
