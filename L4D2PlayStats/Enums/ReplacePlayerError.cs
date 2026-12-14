namespace L4D2PlayStats.Enums;

/// <summary>Why <see cref="Statistics.ReplacePlayer" /> changed nothing.</summary>
public enum ReplacePlayerError
{
    /// <summary>The half does not exist, or the replaced player is not on that side of it.</summary>
    NotInHalf,

    /// <summary>The new player is already on that side of the half.</summary>
    AlreadyInHalf,

    /// <summary>The new player played for the other team in this map.</summary>
    OtherTeam
}
