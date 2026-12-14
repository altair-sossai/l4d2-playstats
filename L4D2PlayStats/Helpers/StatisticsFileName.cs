using System.Globalization;
using System.Text.RegularExpressions;

namespace L4D2PlayStats.Helpers;

/// <summary>
///     The name the plugin gives to a statistics file: <c>yyyy-MM-dd_HH-mm_round_map.txt</c>, for example
///     <c>2023-02-04_03-13_0011_c8m1_apartment.txt</c>.
/// </summary>
/// <param name="When">Date and time of the server, without seconds.</param>
/// <param name="Round">Number of the round since the server started.</param>
/// <param name="MapName">Name of the map.</param>
public partial record StatisticsFileName(DateTime When, int Round, string MapName)
{
    private const string DateFormat = "yyyy-MM-dd_HH-mm";

    public static bool TryParse(string? fileName, out StatisticsFileName? statisticsFileName)
    {
        statisticsFileName = null;

        var match = Pattern().Match(fileName ?? string.Empty);

        if (!match.Success || !DateTime.TryParseExact(match.Groups[1].Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var when))
            return false;

        statisticsFileName = new StatisticsFileName(when, int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture), match.Groups[3].Value);

        return true;
    }

    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{When:yyyy-MM-dd_HH-mm}_{Round:0000}_{MapName}.txt");
    }

    [GeneratedRegex(@"^([0-9]{4}-[0-9]{2}-[0-9]{2}_(?:[01][0-9]|2[0-3])-[0-9]{2})_([0-9]{4})_(.+)\.txt$")]
    private static partial Regex Pattern();
}
