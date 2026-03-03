using YoutubeDownloader.Helpers;
using YoutubeDownloader.Models;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace YoutubeDownloader.Services;

/// <summary>
/// YouTube service implementation using YoutubeExplode.
/// </summary>
public class YoutubeService : IYoutubeService
{
    private readonly YoutubeClient _youtube = new();

    public async Task<VideoInfo> GetVideoInfoAsync(string url, CancellationToken cancellationToken = default)
    {
        var video = await _youtube.Videos.GetAsync(url, cancellationToken);
        var streamManifest = await _youtube.Videos.Streams.GetManifestAsync(video.Id, cancellationToken);

        var qualities = streamManifest
            .GetMuxedStreams()
            .Select(s => s.VideoQuality.Label)
            .Distinct()
            .OrderByDescending(q => ParseQuality(q))
            .ToList();

        return new VideoInfo(
            video.Id,
            video.Title,
            video.Author.ChannelTitle,
            video.Duration ?? TimeSpan.Zero,
            qualities
        );
    }

    public async Task<DownloadResult> DownloadVideoAsync(
        DownloadOptions options,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var video = await _youtube.Videos.GetAsync(options.Url, cancellationToken);
            var streamManifest = await _youtube.Videos.Streams.GetManifestAsync(video.Id, cancellationToken);

            var streamInfo = SelectStream(streamManifest, options.Quality);
            if (streamInfo == null)
            {
                return DownloadResult.Failed("No suitable video stream found.");
            }

            var actualQuality = streamInfo.VideoQuality.Label;
            var safeFileName = FileNameSanitizer.Sanitize(video.Title, video.Id, actualQuality);
            var outputPath = Path.Combine(options.GetOutputDirectory(), safeFileName);

            await _youtube.Videos.Streams.DownloadAsync(
                streamInfo,
                outputPath,
                progress,
                cancellationToken
            );

            return DownloadResult.Successful(outputPath, actualQuality);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return DownloadResult.Failed(ex.Message);
        }
    }

    private static MuxedStreamInfo? SelectStream(StreamManifest manifest, string requestedQuality)
    {
        var muxedStreams = manifest.GetMuxedStreams()
            .OrderByDescending(s => s.VideoQuality.MaxHeight)
            .ToList();

        if (muxedStreams.Count == 0)
            return null;

        if (requestedQuality.Equals("best", StringComparison.OrdinalIgnoreCase))
        {
            return muxedStreams.First();
        }

        // Try to match requested quality
        var targetHeight = ParseQuality(requestedQuality);
        var exactMatch = muxedStreams.FirstOrDefault(s => s.VideoQuality.MaxHeight == targetHeight);
        if (exactMatch != null)
            return exactMatch;

        // Fallback to best available
        return muxedStreams.First();
    }

    private static int ParseQuality(string quality)
    {
        // Extract numeric part from quality string like "720p", "1080p60"
        var numericPart = new string(quality.TakeWhile(char.IsDigit).ToArray());
        return int.TryParse(numericPart, out var height) ? height : 0;
    }
}
