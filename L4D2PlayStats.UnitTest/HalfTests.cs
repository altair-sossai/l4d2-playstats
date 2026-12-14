using L4D2PlayStats.UnitTest.Helpers;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class HalfTests
{
    [TestMethod]
    public void AWipeWithTheTankStillUpGoesToThePlayerWhoDidTheMostDamageAsTank()
    {
        foreach (var half in SampleFile.Read().Halves)
        {
            var tank = half.InfectedPlayers.MaxBy(player => player.DmgTank + player.DmgTankIncap);

            Assert.IsTrue(half.SurvivorsWiped);
            Assert.IsNotNull(half.TankWipe);
            Assert.AreSame(tank, half.TankWipe);
        }
    }

    [TestMethod]
    public void TheDamageToIncapacitatedSurvivorsCountsForTheTankWipe()
    {
        var half = SampleFile.Read().Halves[0];

        foreach (var player in half.InfectedPlayers)
        {
            player.DmgTank = 10;
            player.DmgTankIncap = 0;
        }

        half.InfectedPlayers[2].DmgTankIncap = 1;

        Assert.AreSame(half.InfectedPlayers[2], half.TankWipe);
    }

    [TestMethod]
    public void ATieInTheTankDamageGoesToTheFirstPlayerListed()
    {
        var half = SampleFile.Read().Halves[0];

        foreach (var player in half.InfectedPlayers)
        {
            player.DmgTank = 100;
            player.DmgTankIncap = 0;
        }

        Assert.AreSame(half.InfectedPlayers[0], half.TankWipe);
    }

    [TestMethod]
    public void ThereIsNoTankWipeWhenASurvivorWasStillStanding()
    {
        var half = SampleFile.Read().Halves[0];

        half.Progress!.Survived = 1;

        Assert.IsFalse(half.SurvivorsWiped);
        Assert.IsNull(half.TankWipe);
    }

    [TestMethod]
    public void AWipeAfterTheTankDiedIsNotATankWipe()
    {
        var half = SampleFile.Read().Halves[0];

        half.RoundHalf!.StopTimeTank = half.RoundHalf.EndTime!.Value.AddSeconds(-30);

        Assert.IsTrue(half.SurvivorsWiped);
        Assert.IsNull(half.TankWipe);
    }

    [TestMethod]
    public void AWipeInAHalfWithoutATankIsNotATankWipe()
    {
        var half = SampleFile.Read().Halves[0];

        half.RoundHalf!.StartTimeTank = null;
        half.RoundHalf.StopTimeTank = null;

        Assert.IsTrue(half.SurvivorsWiped);
        Assert.IsNull(half.TankWipe);
    }

    [TestMethod]
    public void ThereIsNoTankWipeWhenTheTimesOfTheHalfAreMissing()
    {
        var half = SampleFile.Read().Halves[0];

        half.RoundHalf!.EndTime = null;
        half.RoundHalf.StopTimeTank = null;

        Assert.IsNull(half.TankWipe);
        Assert.IsNull(new Statistics.Half().TankWipe);
        Assert.IsFalse(new Statistics.Half().SurvivorsWiped);
    }

    [TestMethod]
    public void ATankThatNeverHitASurvivorGivesNoTankWipe()
    {
        var half = SampleFile.Read().Halves[0];

        foreach (var player in half.InfectedPlayers)
        {
            player.DmgTank = 0;
            player.DmgTankIncap = 0;
        }

        Assert.IsNull(half.TankWipe);
    }

    [TestMethod]
    public void ATankDrivenByABotGivesNoTankWipe()
    {
        var half = SampleFile.Read().Halves[0];

        foreach (var player in half.InfectedPlayers)
        {
            player.DmgTank = 0;
            player.DmgTankIncap = 0;
        }

        half.InfectedPlayers.Add(new InfectedPlayer { SteamId = "BOT", DmgTank = 500 });

        Assert.IsNull(half.TankWipe);
    }

    [TestMethod]
    public void TheMvpsAndTheLvpAreThePlayersWithTheHighestNumbers()
    {
        foreach (var half in SampleFile.Read().Halves)
        {
            Assert.AreEqual(half.Players.Max(player => player.SiDamage), half.MvpSiDamage!.SiDamage);
            Assert.AreEqual(half.Players.Max(player => player.Common), half.MvpCommon!.Common);
        }
    }

    [TestMethod]
    public void APlayerWithNothingIsNeverTheMvpOrTheLvp()
    {
        var half = SampleFile.Read().Halves[0];

        foreach (var player in half.Players)
        {
            player.SiDamage = 0;
            player.Common = 0;
            player.FfGiven = 0;
        }

        Assert.IsNull(half.MvpSiDamage);
        Assert.IsNull(half.MvpCommon);
        Assert.IsNull(half.LvpFfGiven);
        Assert.HasCount(4, half.LvpsFfGiven.ToList());

        half.Players[2].FfGiven = 1;

        Assert.AreSame(half.Players[2], half.LvpFfGiven);
    }
}
