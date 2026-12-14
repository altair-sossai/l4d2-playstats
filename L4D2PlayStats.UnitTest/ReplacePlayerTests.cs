using System.Globalization;
using L4D2PlayStats.Enums;
using L4D2PlayStats.UnitTest.Helpers;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class ReplacePlayerTests
{
    // In the sample, team A plays the first half as survivors and the second as infected.
    private const int FirstHalf = 0;
    private const int SecondHalf = 1;
    private const long Stranger = 76561198000000888;

    [TestMethod]
    public void OnlyTheChosenLineChangesAndKeepsItsNumbers()
    {
        var original = SampleFile.Read();
        var statistics = SampleFile.Read();
        var left = Id(statistics.Halves[FirstHalf].Players[0]);

        Assert.IsNull(statistics.ReplacePlayer(FirstHalf, true, left, Stranger, "New guy"));

        var before = Lines(original);
        var after = Lines(statistics);
        var changed = Enumerable.Range(0, before.Count).Where(i => before[i] != after[i]).ToList();

        Assert.HasCount(before.Count + 1, after);
        Assert.AreEqual(before[changed[0]].Replace(original.Halves[FirstHalf].Players[0].SteamId!, "STEAM_1:0:19867580"), after[changed[0]]);
        Assert.HasCount(1, changed);
        Assert.AreEqual("21;STEAM_1:0:19867580;New guy", after[^1]);
    }

    [TestMethod]
    [DataRow(FirstHalf, true)]
    [DataRow(FirstHalf, false)]
    [DataRow(SecondHalf, true)]
    [DataRow(SecondHalf, false)]
    public void TheObjectEndsLikeTheFileReadAgain(int half, bool survivor)
    {
        var statistics = SampleFile.Read();
        var left = Id(survivor ? statistics.Halves[half].Players[1] : statistics.Halves[half].InfectedPlayers[1]);

        Assert.IsNull(statistics.ReplacePlayer(half, survivor, left, Stranger, "New guy"));

        var reread = new Statistics(statistics.ToString());

        Assert.AreEqual(reread.ToString(), statistics.ToString());
        Assert.IsTrue(statistics.IsComplete);
        CollectionAssert.AreEqual(Names(reread.TeamA), Names(statistics.TeamA));
        CollectionAssert.AreEqual(Names(reread.TeamB), Names(statistics.TeamB));

        for (var i = 0; i < statistics.Halves.Count; i++)
        {
            CollectionAssert.AreEqual(reread.Halves[i].Players.Select(player => player.PlayerName).ToList(), statistics.Halves[i].Players.Select(player => player.PlayerName).ToList());
            CollectionAssert.AreEqual(reread.Halves[i].InfectedPlayers.Select(player => player.PlayerName).ToList(), statistics.Halves[i].InfectedPlayers.Select(player => player.PlayerName).ToList());
        }
    }

    [TestMethod]
    public void APlayerTheFileAlreadyListsKeepsTheirName()
    {
        var statistics = SampleFile.Read();
        var playing = statistics.TeamA.Concat(statistics.TeamB).ToHashSet();
        var spectator = statistics.PlayerNames.First(playerName => !playing.Contains(playerName) && playerName.CommunityId != null);

        Assert.IsNull(statistics.ReplacePlayer(FirstHalf, true, Id(statistics.Halves[FirstHalf].Players[0]), Id(spectator), "Other name"));
        Assert.HasCount(20, statistics.PlayerNames);
        Assert.AreEqual(spectator.Name, statistics.Halves[FirstHalf].Players[0].PlayerName);
    }

    [TestMethod]
    [DataRow(" Some\r\nName ", "Some  Name")]
    [DataRow("a;b", "a;b")]
    [DataRow(" \n ", "76561198000000888")]
    [DataRow(null, "76561198000000888")]
    public void TheNewNameAlwaysFitsOnOneLine(string? name, string expected)
    {
        var statistics = SampleFile.Read();

        statistics.ReplacePlayer(FirstHalf, true, Id(statistics.Halves[FirstHalf].Players[0]), Stranger, name);

        Assert.AreEqual(expected, new Statistics(statistics.ToString()).Halves[FirstHalf].Players[0].PlayerName);
    }

    [TestMethod]
    public void ARefusedReplacementSaysWhyAndChangesNothing()
    {
        var statistics = SampleFile.Read();
        var content = statistics.ToString();
        var (first, teammate) = (Id(statistics.Halves[FirstHalf].Players[0]), Id(statistics.Halves[FirstHalf].Players[1]));
        var rival = Id(statistics.Halves[SecondHalf].Players[0]);

        Assert.AreEqual(ReplacePlayerError.NotInHalf, statistics.ReplacePlayer(-1, true, first, Stranger, null));
        Assert.AreEqual(ReplacePlayerError.NotInHalf, statistics.ReplacePlayer(2, true, first, Stranger, null));
        Assert.AreEqual(ReplacePlayerError.NotInHalf, statistics.ReplacePlayer(FirstHalf, false, first, Stranger, null));
        Assert.AreEqual(ReplacePlayerError.AlreadyInHalf, statistics.ReplacePlayer(FirstHalf, true, first, teammate, null));
        Assert.AreEqual(ReplacePlayerError.OtherTeam, statistics.ReplacePlayer(FirstHalf, true, first, rival, null));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => statistics.ReplacePlayer(FirstHalf, true, first, 123, null));
        Assert.AreEqual(content, statistics.ToString());
    }

    private static long Id(L4D2PlayStats.Steam.SteamUser player)
    {
        return long.Parse(player.CommunityId!, CultureInfo.InvariantCulture);
    }

    private static List<string?> Names(List<PlayerName> names)
    {
        return [.. names.Select(playerName => playerName.Name)];
    }

    private static List<string> Lines(Statistics statistics)
    {
        return [.. statistics.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries)];
    }
}
