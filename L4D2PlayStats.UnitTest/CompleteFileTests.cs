using L4D2PlayStats.UnitTest.Helpers;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class CompleteFileTests
{
    [TestMethod]
    public void TheFileOfAFinishedMapIsComplete()
    {
        Assert.IsTrue(SampleFile.Read().IsComplete);
    }

    [TestMethod]
    public void AnEmptyFileIsNotComplete()
    {
        Assert.IsFalse(new Statistics().IsComplete);
    }

    [TestMethod]
    [DataRow("[Gameround:")]
    [DataRow("[RoundHalf:1]")]
    [DataRow("[Progress:B]")]
    [DataRow("[Players:B]")]
    [DataRow("[InfectedPlayers:B]")]
    [DataRow("[Scoring:]")]
    [DataRow("[PlayerNames:]")]
    public void AFileWrittenOnlyUpToOneOfTheSectionsIsNotComplete(string section)
    {
        var content = SampleFile.Content();
        var cut = content.IndexOf(section, StringComparison.Ordinal);

        Assert.IsGreaterThanOrEqualTo(0, cut);
        Assert.IsFalse(new Statistics(content[..cut]).IsComplete);
    }

    [TestMethod]
    public void EveryPartOfTheFileIsRequired()
    {
        var changes = new Action<Statistics>[]
        {
            statistics => statistics.GameRound = null,
            statistics => statistics.GameRound!.Round = 0,
            statistics => statistics.GameRound!.TeamSize = 0,
            statistics => statistics.GameRound!.ConfigurationName = "",
            statistics => statistics.GameRound!.MapName = null,
            statistics => statistics.Halves.RemoveAt(1),
            statistics => statistics.Halves.Add(statistics.Halves[0]),
            statistics => statistics.Halves[1].RoundHalf = null,
            statistics => statistics.Halves[1].Progress = null,
            statistics => statistics.Halves[1].Players.Clear(),
            statistics => statistics.Halves[1].InfectedPlayers.Clear(),
            statistics => statistics.Scoring = null,
            statistics => statistics.Scoring!.TeamA = null,
            statistics => statistics.Scoring!.TeamB = null,
            statistics => statistics.PlayerNames.Clear(),
            statistics => statistics.TeamA.Clear(),
            statistics => statistics.TeamB.Clear(),
            statistics => statistics.MapStart = null,
            statistics => statistics.MapEnd = null
        };

        for (var i = 0; i < changes.Length; i++)
        {
            var statistics = SampleFile.Read();

            changes[i](statistics);

            Assert.IsFalse(statistics.IsComplete, $"Change {i}");
        }
    }

    [TestMethod]
    public void TheHalfAndTheSurvivorsOfEachTeamAreFound()
    {
        var statistics = SampleFile.Read();

        Assert.AreSame(statistics.Halves[0], statistics.HalfOf('A'));
        Assert.AreSame(statistics.Halves[1], statistics.HalfOf('B'));
        Assert.IsNull(statistics.HalfOf('C'));
        CollectionAssert.AreEquivalent(statistics.TeamA, statistics.SurvivorsOf('A'));
        CollectionAssert.AreEquivalent(statistics.TeamB, statistics.SurvivorsOf('B'));
        Assert.IsEmpty(statistics.SurvivorsOf('C'));
        CollectionAssert.AreEqual(statistics.PlayerNames.Where(statistics.TeamA.Contains).ToList(), statistics.SurvivorsOf('A'));
    }

    [TestMethod]
    public void ABotIsNotASurvivorOfATeam()
    {
        var statistics = SampleFile.Read();

        statistics.Halves[0].Players.Add(new Player { SteamId = "BOT" });
        statistics.PlayerNames.Add(new PlayerName { Index = 99, SteamId = "BOT", Name = "Bill" });

        Assert.HasCount(4, statistics.SurvivorsOf('A'));
    }
}
