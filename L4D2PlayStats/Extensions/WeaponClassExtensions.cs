using L4D2PlayStats.Enums;
using L4D2PlayStats.Models;

namespace L4D2PlayStats.Extensions;

public static class WeaponClassExtensions
{
    /// <summary>The fields of <see cref="PlayerStats" /> of the weapon class.</summary>
    public static WeaponStats Stats(this WeaponClass weapon)
    {
        return weapon switch
        {
            WeaponClass.Shotgun => new WeaponStats(PlayerStats.ShotsShotgun, PlayerStats.HitsShotgun, PlayerStats.HitsSiShotgun, PlayerStats.HitsTankShotgun, null, null),
            WeaponClass.Smg => new WeaponStats(PlayerStats.ShotsSmg, PlayerStats.HitsSmg, PlayerStats.HitsSiSmg, PlayerStats.HitsTankSmg, PlayerStats.HeadshotsSmg, PlayerStats.HeadshotsSiSmg),
            WeaponClass.Sniper => new WeaponStats(PlayerStats.ShotsSniper, PlayerStats.HitsSniper, PlayerStats.HitsSiSniper, PlayerStats.HitsTankSniper, PlayerStats.HeadshotsSniper, PlayerStats.HeadshotsSiSniper),
            WeaponClass.Pistol => new WeaponStats(PlayerStats.ShotsPistol, PlayerStats.HitsPistol, PlayerStats.HitsSiPistol, PlayerStats.HitsTankPistol, PlayerStats.HeadshotsPistol, PlayerStats.HeadshotsSiPistol),
            _ => throw new ArgumentOutOfRangeException(nameof(weapon), weapon, null)
        };
    }
}
