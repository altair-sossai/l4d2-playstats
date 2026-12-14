using System.Globalization;
using L4D2PlayStats.Extensions;
using L4D2PlayStats.Steam;

namespace L4D2PlayStats;

public class PlayerName : SteamUser
{
    public PlayerName()
    {
    }

    public PlayerName(string line)
        : this(line.Queue(3))
    {
    }

    private PlayerName(Queue<string> queue)
    {
        Index = queue.DequeueAsInt();
        SteamId = queue.Dequeue();
        Name = queue.Dequeue();
    }

    public int Index { get; set; }
    public string? Name { get; set; }

    /// <summary>
    ///     The name in one line and without spaces around it, or <see langword="null" /> when nothing is left: each name
    ///     takes one line of the file, so a line break would cut it.
    /// </summary>
    public static string? Clean(string? name)
    {
        var clean = name?.Replace('\r', ' ').Replace('\n', ' ').Trim();

        return string.IsNullOrEmpty(clean) ? null : clean;
    }

    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Index};{SteamId};{Name}");
    }
}