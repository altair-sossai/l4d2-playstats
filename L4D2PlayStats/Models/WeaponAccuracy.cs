namespace L4D2PlayStats.Models;

/// <summary>What a player did with one weapon class, with the rates from 0 to 1 (0 when there is nothing to divide by).</summary>
public record WeaponAccuracy(int Shots, int Hits, int HitsSi, int HitsTank, int Headshots, int HeadshotsSi)
{
    /// <summary>Hits over shots.</summary>
    public decimal HitsRate => Rate(Hits, Shots);

    /// <summary>Hits on special infected over hits.</summary>
    public decimal HitsSiRate => Rate(HitsSi, Hits);

    /// <summary>Hits on the Tank over hits.</summary>
    public decimal HitsTankRate => Rate(HitsTank, Hits);

    /// <summary>Headshots over the hits that were not on the Tank, which has no headshots.</summary>
    public decimal HeadshotsRate => Rate(Headshots, Hits - HitsTank);

    /// <summary>Headshots on special infected over hits on special infected.</summary>
    public decimal HeadshotsSiRate => Rate(HeadshotsSi, HitsSi);

    private static decimal Rate(int value, int total)
    {
        return total > 0 ? value / (decimal)total : 0;
    }
}
