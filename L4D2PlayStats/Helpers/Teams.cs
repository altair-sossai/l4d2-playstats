namespace L4D2PlayStats.Helpers;

/// <summary>The letters the plugin gives to the two teams.</summary>
public static class Teams
{
    public const char A = 'A';
    public const char B = 'B';

    /// <summary>The other team, or <see langword="null" /> when the letter is not of a team.</summary>
    public static char? Opposite(char? team)
    {
        return team switch
        {
            A => B,
            B => A,
            _ => null
        };
    }
}
