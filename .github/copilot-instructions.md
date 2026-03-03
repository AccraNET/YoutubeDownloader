# Copilot Instructions for YoutubeDownloader

## Project Overview

A .NET 8.0 CLI tool for downloading YouTube videos in MP4 format.

## Build and Run

```bash
# Build
dotnet build

# Run with a YouTube URL
dotnet run -- "https://youtube.com/watch?v=VIDEO_ID"

# Specify quality
dotnet run -- "https://youtube.com/watch?v=VIDEO_ID" --quality 720p
```

## Architecture

Simple layered architecture:

```
YoutubeDownloader/
├── Program.cs              # Entry point
├── Commands/
│   └── DownloadCommand.cs  # CLI command handler (System.CommandLine)
├── Services/
│   ├── IYoutubeService.cs  # Interface for YouTube operations
│   └── YoutubeService.cs   # Implementation using YoutubeExplode
├── Models/
│   ├── VideoInfo.cs        # Video metadata record
│   ├── DownloadOptions.cs  # User options record
│   └── DownloadResult.cs   # Operation result record
└── Helpers/
    └── FileNameSanitizer.cs # Safe filename generation
```

## Key Dependencies

- **YoutubeExplode** - YouTube video/stream extraction
- **System.CommandLine** - CLI argument parsing
- **Spectre.Console** - Progress bar and formatted output

## Conventions

- **Namespace**: `YoutubeDownloader` (sub-namespaces for layers: `.Models`, `.Services`, `.Commands`, `.Helpers`)
- **Nullable Reference Types**: Enabled - use appropriate annotations
- **Records**: Used for immutable data (VideoInfo, DownloadOptions, DownloadResult)
- **File Naming**: Downloaded files follow pattern `{Title}_{VideoId}_{Quality}.mp4`
