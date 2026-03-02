using System.Text.RegularExpressions;

namespace FakeBook.Application.Helpers;

public static class YoutubeHelper
{
    public static string ExtractVideoId(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null!;

        // Patrones comunes de URLs de YouTube
        var patterns = new[]
        {
            @"(?:https?:)?(?:\/\/)?(?:www\.)?(?:youtube\.com\/watch\?v=|youtu\.be\/)([\w\-]+)",
            @"(?:https?:)?(?:\/\/)?(?:www\.)?youtube\.com\/embed\/([\w\-]+)",
            @"(?:https?:)?(?:\/\/)?(?:www\.)?youtube\.com\/v\/([\w\-]+)"
        };

        foreach (var pattern in patterns)
        {
            var match = Regex.Match(url, pattern);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value;
            }
        }

        return null!;
    }

    public static string GetEmbedUrl(string videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId))
            return null!;

        return $"https://www.youtube.com/embed/{videoId}";
    }

    public static bool IsValidYouTubeUrl(string url)
    {
        return !string.IsNullOrWhiteSpace(ExtractVideoId(url));
    }
}