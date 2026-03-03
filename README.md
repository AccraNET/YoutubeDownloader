# YoutubeDownloader

A command-line tool for downloading YouTube videos in MP4 format, built with .NET 8.0.

## Features

- **Quality Selection** - Choose video quality (720p, 1080p, etc.) or let it pick the best available
- **Progress Bar** - Real-time download progress with percentage indicator
- **Smart File Naming** - Files saved as `{Title}_{VideoId}_{Quality}.mp4`
- **Cross-Platform** - Works on Windows, Linux, and macOS
- **Self-Contained** - Can be published as a single executable with no dependencies

## Installation

### Build from Source

```bash
# Clone the repository
git clone https://github.com/AccraNET/YoutubeDownloader.git
cd YoutubeDownloader

# Build
dotnet build

# Run
dotnet run -- "https://youtube.com/watch?v=VIDEO_ID"
```

### Download Binary

Download the pre-built executable from the [Releases](https://github.com/AccraNET/YoutubeDownloader/releases) page.

## Usage

```bash
# Basic usage - downloads at best available quality
YoutubeDownloader "https://youtube.com/watch?v=VIDEO_ID"

# Specify quality
YoutubeDownloader "https://youtube.com/watch?v=VIDEO_ID" --quality 720p
YoutubeDownloader "https://youtube.com/watch?v=VIDEO_ID" -q 1080p

# Show help
YoutubeDownloader --help
```

### Options

| Option | Short | Description | Default |
|--------|-------|-------------|---------|
| `--quality` | `-q` | Video quality (e.g., 720p, 1080p, best) | `best` |
| `--help` | `-h` | Show help information | - |
| `--version` | | Show version information | - |

## Architecture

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
├── Helpers/
│   └── FileNameSanitizer.cs # Safe filename generation
└── docs/
    └── PLAN.md             # Development planning notes
```

### Layers

- **Commands** - CLI argument parsing and user interaction (System.CommandLine + Spectre.Console)
- **Services** - Business logic for YouTube video extraction and download
- **Models** - Immutable data records for passing data between layers
- **Helpers** - Utility functions (filename sanitization)

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| [YoutubeExplode](https://github.com/Tyrrrz/YoutubeExplode) | 6.5.7 | YouTube video/stream extraction |
| [System.CommandLine](https://github.com/dotnet/command-line-api) | 2.0.3 | CLI argument parsing |
| [Spectre.Console](https://github.com/spectreconsole/spectre.console) | 0.54.0 | Progress bar and formatted output |

## Publishing

Create a self-contained single-file executable:

```bash
# Windows
dotnet publish -c Release -r win-x64

# Linux
dotnet publish -c Release -r linux-x64

# macOS (Intel)
dotnet publish -c Release -r osx-x64

# macOS (Apple Silicon)
dotnet publish -c Release -r osx-arm64
```

Output location: `bin/Release/net8.0/{runtime}/publish/`

The published executable includes the .NET runtime and all dependencies, so it can run on machines without .NET installed.

## License

MIT
