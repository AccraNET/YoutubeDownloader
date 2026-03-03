namespace YoutubeDownloader.Models;

/// <summary>
/// Represents metadata about a YouTube video.
/// </summary>
public record VideoInfo(
    string Id,
    string Title,
    string Author,
    TimeSpan Duration,
    IReadOnlyList<string> AvailableQualities
);
