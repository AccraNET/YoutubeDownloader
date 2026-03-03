# YoutubeDownloader Development Plan

## Overview

A .NET 8.0 CLI tool for downloading YouTube videos in MP4 format.

## Architecture

Simple layered architecture (Services/Models):

```
YoutubeDownloader/
├── Program.cs              # Entry point
├── Commands/
│   └── DownloadCommand.cs  # CLI command handler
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

## Dependencies

| Package | Purpose |
|---------|---------|
| YoutubeExplode | YouTube video/stream extraction |
| System.CommandLine | CLI argument parsing |
| Spectre.Console | Progress bar and console output |

## Usage

```bash
# Basic usage
dotnet run -- "https://youtube.com/watch?v=VIDEO_ID"

# With quality specification
dotnet run -- "https://youtube.com/watch?v=VIDEO_ID" --quality 720p
```

## Publishing

Single-file, self-contained publishing is configured:

```bash
# Windows
dotnet publish -c Release -r win-x64

# Linux
dotnet publish -c Release -r linux-x64

# macOS
dotnet publish -c Release -r osx-x64
dotnet publish -c Release -r osx-arm64
```

Output: `bin/Release/net8.0/{runtime}/publish/YoutubeDownloader.exe`

## File Naming Convention

Downloaded files follow the pattern: `{Title}_{VideoId}_{Quality}.mp4`
