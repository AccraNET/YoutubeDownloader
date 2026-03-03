using System.Text.RegularExpressions;

namespace YoutubeDownloader.Helpers;

/// <summary>
/// Sanitizes file names by removing invalid characters.
/// </summary>
public static partial class FileNameSanitizer
{
    private static readonly char[] InvalidChars = Path.GetInvalidFileNameChars();

    /// <summary>
    /// Creates a safe filename in the pattern: Title_Id_Quality.mp4
    /// </summary>
    public static string Sanitize(string title, string videoId, string quality)
    {
        var safeTitle = RemoveInvalidChars(title);
        safeTitle = TruncateIfNeeded(safeTitle, 100); // Prevent overly long filenames
        
        return $"{safeTitle}_{videoId}_{quality}.mp4";
    }

    private static string RemoveInvalidChars(string input)
    {
        var result = input;
        foreach (var c in InvalidChars)
        {
            result = result.Replace(c.ToString(), "");
        }
        // Also replace characters that might cause issues
        result = result.Replace("\"", "")
                      .Replace("'", "")
                      .Replace(":", "-")
                      .Replace("|", "-");
        
        // Collapse multiple spaces
        result = MultipleSpacesRegex().Replace(result, " ").Trim();
        
        return result;
    }

    private static string TruncateIfNeeded(string input, int maxLength)
    {
        return input.Length <= maxLength ? input : input[..maxLength];
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultipleSpacesRegex();
}
