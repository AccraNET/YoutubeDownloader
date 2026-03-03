namespace YoutubeDownloader.Models;

/// <summary>
/// Options for downloading a video.
/// </summary>
public record DownloadOptions(
    string Url,
    string Quality = "best",
    string? OutputDirectory = null
)
{
    /// <summary>
    /// Gets the output directory, defaulting to current directory if not specified.
    /// </summary>
    public string GetOutputDirectory() => OutputDirectory ?? Directory.GetCurrentDirectory();
}
