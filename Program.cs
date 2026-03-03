using YoutubeDownloader.Commands;

var rootCommand = DownloadCommand.Create();
return await rootCommand.Parse(args).InvokeAsync();
