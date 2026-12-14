using L4D2PlayStats.Enums;

namespace L4D2PlayStats.Models;

/// <summary>
///     The fields of <see cref="PlayerStats" /> of one weapon class. The plugin does not count headshots for the
///     shotgun, so both headshot fields are <see langword="null" /> for it.
/// </summary>
public record WeaponStats(PlayerStats Shots, PlayerStats Hits, PlayerStats HitsSi, PlayerStats HitsTank, PlayerStats? Headshots, PlayerStats? HeadshotsSi);
