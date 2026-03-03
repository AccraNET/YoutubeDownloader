using YoutubeDownloader.Models;

namespace YoutubeDownloader.Services;

/// <summary>
/// Interface for YouTube video operations.
/// </summary>
public interface IYoutubeService
{
    /// <summary>
    /// Gets information about a video.
    /// </summary>
    Task<VideoInfo> GetVideoInfoAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a video with the specified options.
    /// </summary>
    Task<DownloadResult> DownloadVideoAsync(
        DownloadOptions options,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
