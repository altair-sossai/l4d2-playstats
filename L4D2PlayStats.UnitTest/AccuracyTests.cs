using L4D2PlayStats.Enums;
using L4D2PlayStats.Extensions;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class AccuracyTests
{
    [TestMethod]
    public void EachWeaponReadsItsOwnFields()
    {
        foreach (var weapon in Enum.GetValues<WeaponClass>())
        {
            var stats = weapon.Stats();

            Assert.AreEqual($"Shots{weapon}", stats.Shots.ToString());
            Assert.AreEqual($"Hits{weapon}", stats.Hits.ToString());
            Assert.AreEqual($"HitsSi{weapon}", stats.HitsSi.ToString());
            Assert.AreEqual($"HitsTank{weapon}", stats.HitsTank.ToString());
            Assert.AreEqual(weapon == WeaponClass.Shotgun ? null : $"Headshots{weapon}", stats.Headshots?.ToString());
            Assert.AreEqual(weapon == WeaponClass.Shotgun ? null : $"HeadshotsSi{weapon}", stats.HeadshotsSi?.ToString());
        }
    }

    [TestMethod]
    public void TheRatesLeaveTheTankOutOfTheHeadshots()
    {
        var player = new Player { ShotsSmg = 200, HitsSmg = 100, HitsSiSmg = 40, HitsTankSmg = 50, HeadshotsSmg = 10, HeadshotsSiSmg = 8 };
        var accuracy = player.Accuracy(WeaponClass.Smg);

        Assert.AreEqual(0.5m, accuracy.HitsRate);
        Assert.AreEqual(0.4m, accuracy.HitsSiRate);
        Assert.AreEqual(0.5m, accuracy.HitsTankRate);
        Assert.AreEqual(0.2m, accuracy.HeadshotsRate);
        Assert.AreEqual(0.2m, accuracy.HeadshotsSiRate);
    }

    [TestMethod]
    public void WithoutShotsEveryRateIsZero()
    {
        foreach (var weapon in Enum.GetValues<WeaponClass>())
        {
            var accuracy = new Player().Accuracy(weapon);

            Assert.AreEqual(0m, accuracy.HitsRate + accuracy.HitsSiRate + accuracy.HitsTankRate + accuracy.HeadshotsRate + accuracy.HeadshotsSiRate);
        }
    }

    [TestMethod]
    public void TheTotalsAddTheVariationsOfEachPlay()
    {
        var player = new Player { Skeets = 1, SkeetsHurt = 2, SkeetsMelee = 4, Levels = 8, LevelsHurt = 16, Crowns = 32, CrownsHurt = 64, AvgClearTime = 1250 };

        Assert.AreEqual(7, player.SkeetsTotal);
        Assert.AreEqual(24, player.LevelsTotal);
        Assert.AreEqual(96, player.CrownsTotal);
        Assert.AreEqual(1.25m, player.AvgClearSeconds);
        Assert.AreEqual(30, new InfectedPlayer { DmgTank = 10, DmgTankIncap = 20 }.DmgTankTotal);
    }
}
