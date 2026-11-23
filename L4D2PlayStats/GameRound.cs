using System.Globalization;
using L4D2PlayStats.Extensions;

namespace L4D2PlayStats;

public class GameRound
{
    public GameRound()
    {
    }

    public GameRound(string line)
        : this(line.Queue())
    {
    }

    private GameRound(Queue<string> queue)
    {
        Round = queue.DequeueAsInt();

        var date = queue.Dequeue();
        var time = queue.Dequeue();
        var dateTime = $"{date} {time}";

        When = DateTime.ParseExact(dateTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        TeamSize = queue.DequeueAsInt();
        ConfigurationName = queue.Dequeue();
        MapName = queue.Dequeue();
    }

    public int Round { get; set; }
    public DateTime When { get; set; }
    public int TeamSize { get; set; }
    public string? ConfigurationName { get; set; }
    public string? MapName { get; set; }

    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Round};{When:yyyy-MM-dd};{When:HH:mm};{TeamSize};{ConfigurationName};{MapName};");
    }
}