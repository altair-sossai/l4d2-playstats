using System.Text;
using L4D2PlayStats.UnitTest.Helpers;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class StatisticsTests
{
    [TestMethod]
    public void FullMapStatistics()
    {
        var type = typeof(StatisticsTests);
        var assembly = type.Assembly;
        const string resourceName = "L4D2PlayStats.UnitTest.Statistics.2023-02-04_03-13_0011_c8m1_apartment.txt";

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var streamReader = new StreamReader(stream, Encoding.UTF8);
        var content = streamReader.ReadToEnd();

        var statistics = new Statistics(content);

        Assert.IsNotNull(statistics.GameRound);
        Assert.HasCount(2, statistics.Halves);
        Assert.IsNotNull(statistics.Scoring);
        Assert.HasCount(20, statistics.PlayerNames);
        Assert.HasCount(4, statistics.TeamA);
        Assert.HasCount(4, statistics.TeamB);
        Assert.AreEqual(new DateTime(2023, 2, 4, 3, 10, 6, DateTimeKind.Utc), statistics.MapStart);
        Assert.AreEqual(new DateTime(2023, 2, 4, 3, 18, 37, DateTimeKind.Utc), statistics.MapEnd);
        Assert.AreEqual(new TimeSpan(0, 8, 31), statistics.MapElapsed);

        var firstHalf = statistics.Halves[0];
        Assert.IsNotNull(firstHalf.RoundHalf);
        Assert.AreEqual(0, firstHalf.RoundHalf!.Round);
        Assert.IsNotNull(firstHalf.Progress);
        Assert.AreEqual(0, firstHalf.Progress!.Round);
        Assert.HasCount(4, firstHalf.Players);
        Assert.HasCount(4, firstHalf.InfectedPlayers);

        var secondHalf = statistics.Halves[1];
        Assert.IsNotNull(secondHalf.RoundHalf);
        Assert.AreEqual(1, secondHalf.RoundHalf!.Round);
        Assert.IsNotNull(secondHalf.Progress);
        Assert.AreEqual(1, secondHalf.Progress!.Round);
        Assert.HasCount(4, secondHalf.Players);
        Assert.HasCount(4, secondHalf.InfectedPlayers);

        char[] separator = ['\r', '\n'];

        var conentLines = content.Split(separator, StringSplitOptions.RemoveEmptyEntries);
        var statisticsLines = statistics.ToString().Split(separator, StringSplitOptions.RemoveEmptyEntries);

        Assert.HasCount(conentLines.Length, statisticsLines);

        for (var i = 0; i < conentLines.Length; i++)
            Assert.AreEqual(conentLines[i], statisticsLines[i]);
    }

    // pt-BR, es-ES and de-DE use a comma for decimals; sv-SE and fi-FI write the minus sign as U+2212 and fi-FI
    // separates hours and minutes with a dot; th-TH counts years in the Buddhist calendar; fa-IR does not even
    // read "-1443" with its own rules. The file must be read and written the same way in all of them.
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("pt-BR")]
    [DataRow("es-ES")]
    [DataRow("de-DE")]
    [DataRow("sv-SE")]
    [DataRow("fi-FI")]
    [DataRow("th-TH")]
    [DataRow("fa-IR")]
    public void ShouldReadAndWriteTheSameContentWhateverTheCurrentCulture(string cultureName)
    {
        var content = ReadSampleFile();

        using var _ = new CultureScope(cultureName);

        var statistics = new Statistics(content);

        Assert.AreEqual(new DateTime(2023, 2, 4, 3, 13, 0), statistics.GameRound!.When);
        Assert.AreEqual(11629.93m, statistics.Halves[0].Progress!.MaxFlowDist);
        Assert.AreEqual(-1443, statistics.Scoring!.TeamA!.FirstScoresSet);
        Assert.AreEqual(-1501, statistics.Scoring.TeamB!.FirstScoresSet);

        char[] separator = ['\r', '\n'];

        var contentLines = content.Split(separator, StringSplitOptions.RemoveEmptyEntries);
        var statisticsLines = statistics.ToString().Split(separator, StringSplitOptions.RemoveEmptyEntries);

        Assert.HasCount(contentLines.Length, statisticsLines);

        for (var i = 0; i < contentLines.Length; i++)
            Assert.AreEqual(contentLines[i], statisticsLines[i]);
    }

    [TestMethod]
    [DataRow("pt-BR")]
    [DataRow("sv-SE")]
    public void ChangingTheScoreShouldKeepTheRestOfTheFileIntact(string cultureName)
    {
        var content = ReadSampleFile();

        using var _ = new CultureScope(cultureName);

        var statistics = new Statistics(content);
        statistics.Scoring!.TeamA!.Score = 500;
        statistics.Scoring.TeamB!.Score = 450;

        var reread = new Statistics(statistics.ToString());

        Assert.AreEqual(500, reread.Scoring!.TeamA!.Score);
        Assert.AreEqual(450, reread.Scoring.TeamB!.Score);
        Assert.AreEqual(-1443, reread.Scoring.TeamA.FirstScoresSet);
        Assert.AreEqual(11629.93m, reread.Halves[0].Progress!.MaxFlowDist);
        Assert.AreEqual(statistics.GameRound!.When, reread.GameRound!.When);
        Assert.AreEqual(statistics.MapStart, reread.MapStart);
        Assert.AreEqual(statistics.MapEnd, reread.MapEnd);
    }

    [TestMethod]
    public void ASteamAccountListedTwiceInPlayerNamesShouldNotPreventReadingTheFile()
    {
        var content = ReadSampleFile();
        var survivor = new Statistics(content).Halves[0].Players[0];

        var lines = content.Replace("\r\n", "\n").Split('\n').ToList();
        var header = lines.FindIndex(l => l.StartsWith("[PlayerNames:]"));
        var endOfSection = lines.FindIndex(header + 1, string.IsNullOrWhiteSpace);

        // The duplicate goes after the real entry, so the first name listed is the one kept.
        lines.Insert(endOfSection < 0 ? lines.Count : endOfSection, $"99;{survivor.SteamId};Another name");

        var parsed = Statistics.TryParse(string.Join("\n", lines), out var statistics);

        Assert.IsTrue(parsed);
        Assert.HasCount(21, statistics!.PlayerNames);
        Assert.AreEqual(survivor.PlayerName, statistics.Halves[0].Players[0].PlayerName);
    }

    private static string ReadSampleFile()
    {
        const string resourceName = "L4D2PlayStats.UnitTest.Statistics.2023-02-04_03-13_0011_c8m1_apartment.txt";

        using var stream = typeof(StatisticsTests).Assembly.GetManifestResourceStream(resourceName)!;
        using var streamReader = new StreamReader(stream, Encoding.UTF8);

        return streamReader.ReadToEnd();
    }

    [TestMethod]
    public void TryParse_MustReturnTrueWhenContentIsValid()
    {
        var type = typeof(StatisticsTests);
        var assembly = type.Assembly;
        const string resourceName = "L4D2PlayStats.UnitTest.Statistics.2023-02-04_03-13_0011_c8m1_apartment.txt";

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var streamReader = new StreamReader(stream, Encoding.UTF8);
        var content = streamReader.ReadToEnd();

        var result = Statistics.TryParse(content, out var statistics);

        Assert.IsTrue(result);
        Assert.IsNotNull(statistics);
    }

    [TestMethod]
    public void TryParse_MustReturnFalseWhenContentIsInvalid()
    {
        const string content = "";

        var result = Statistics.TryParse(content, out var statistics);

        Assert.IsFalse(result);
        Assert.IsNull(statistics);
    }
}