using System.CommandLine;
using Spectre.Console;
using YoutubeDownloader.Models;
using YoutubeDownloader.Services;

namespace YoutubeDownloader.Commands;

/// <summary>
/// Command handler for downloading YouTube videos.
/// </summary>
public static class DownloadCommand
{
    public static RootCommand Create()
    {
        var urlArgument = new Argument<string>("url")
        {
            Description = "The YouTube video URL to download"
        };

        var qualityOption = new Option<string>("--quality", "-q")
        {
            Description = "Video quality (e.g., 720p, 1080p, best)",
            DefaultValueFactory = _ => "best"
        };

        var rootCommand = new RootCommand("YouTube video downloader CLI tool")
        {
            urlArgument,
            qualityOption
        };

        rootCommand.SetAction(async (parseResult, cancellationToken) =>
        {
            var url = parseResult.GetValue(urlArgument)!;
            var quality = parseResult.GetValue(qualityOption)!;
            await HandleDownloadAsync(url, quality, cancellationToken);
        });

        return rootCommand;
    }

    private static async Task HandleDownloadAsync(string url, string quality, CancellationToken cancellationToken)
    {
        var youtubeService = new YoutubeService();
        var options = new DownloadOptions(url, quality);

        try
        {
            // Show video info
            AnsiConsole.MarkupLine("[blue]Fetching video information...[/]");
            var videoInfo = await youtubeService.GetVideoInfoAsync(url);

            AnsiConsole.MarkupLine($"[green]Title:[/] {Markup.Escape(videoInfo.Title)}");
            AnsiConsole.MarkupLine($"[green]Author:[/] {Markup.Escape(videoInfo.Author)}");
            AnsiConsole.MarkupLine($"[green]Duration:[/] {videoInfo.Duration:hh\\:mm\\:ss}");
            AnsiConsole.MarkupLine($"[green]Available qualities:[/] {string.Join(", ", videoInfo.AvailableQualities)}");
            AnsiConsole.WriteLine();

            // Download with progress bar
            DownloadResult result = null!;
            
            await AnsiConsole.Progress()
                .AutoClear(false)
                .HideCompleted(false)
                .Columns(
                    new TaskDescriptionColumn(),
                    new ProgressBarColumn(),
                    new PercentageColumn(),
                    new SpinnerColumn())
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask($"[yellow]Downloading ({quality})[/]");
                    task.MaxValue = 100;

                    var progress = new Progress<double>(p =>
                    {
                        task.Value = p * 100;
                    });

                    result = await youtubeService.DownloadVideoAsync(options, progress);
                    task.Value = 100;
                });

            // Show result
            if (result.Success)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[green]✓ Download complete![/]");
                AnsiConsole.MarkupLine($"[green]Quality:[/] {result.ActualQuality}");
                AnsiConsole.MarkupLine($"[green]Saved to:[/] {Markup.Escape(result.FilePath!)}");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]✗ Download failed: {Markup.Escape(result.ErrorMessage!)}[/]");
                Environment.ExitCode = 1;
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {Markup.Escape(ex.Message)}[/]");
            Environment.ExitCode = 1;
        }
    }
}
