using System.Text.RegularExpressions;

namespace QuizesApi.Helpers;

/// <summary>
/// fatma: Helper to encode/decode exam duration (in minutes) inside ExamDescription
/// so teachers can set a custom exam duration without altering database tables or EF models.
/// </summary>
public static class ExamDurationHelper
{
    private static readonly Regex DurationTagRegex =
        new(@"\s*<!--duration:(\d+)-->\s*$", RegexOptions.Compiled);

    public static string EncodeDescriptionWithDuration(string? description, int? durationMinutes)
    {
        var (cleanDesc, _) = ExtractDurationAndCleanDescription(description);
        if (durationMinutes.HasValue && durationMinutes.Value > 0)
        {
            return string.IsNullOrEmpty(cleanDesc)
                ? $"<!--duration:{durationMinutes.Value}-->"
                : $"{cleanDesc}\n<!--duration:{durationMinutes.Value}-->";
        }
        return cleanDesc;
    }

    public static (string CleanDescription, int? DurationMinutes) ExtractDurationAndCleanDescription(string? rawDescription)
    {
        if (string.IsNullOrEmpty(rawDescription))
            return (string.Empty, null);

        var match = DurationTagRegex.Match(rawDescription);
        if (!match.Success)
            return (rawDescription, null);

        int? duration = int.TryParse(match.Groups[1].Value, out int parsed) && parsed > 0
            ? parsed
            : null;

        string clean = DurationTagRegex.Replace(rawDescription, string.Empty).TrimEnd();
        return (clean, duration);
    }
}
