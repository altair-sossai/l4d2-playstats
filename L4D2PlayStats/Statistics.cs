using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using L4D2PlayStats.Enums;
using L4D2PlayStats.Helpers;
using L4D2PlayStats.Steam;

namespace L4D2PlayStats;

public class Statistics
{
    public Statistics()
    {
    }

    public Statistics(string content)
    {
        var lines = content.Split('\n').Select(l => l.Trim());
        var queue = new Queue<string>(lines);

        while (queue.Any())
        {
            var line = queue.Dequeue();

            if (string.IsNullOrEmpty(line))
                continue;

            if (Regex.IsMatch(line, @"\[Gameround:\d+\]"))
                GameRound = new GameRound(queue.Dequeue());

            else if (Regex.IsMatch(line, @"\[RoundHalf:\d\]"))
                AddRoundHalf(new RoundHalf(queue.Dequeue()));

            else if (Regex.IsMatch(line, @"\[Progress:\w\]"))
                AddProgress(new Progress(queue.Dequeue()));

            else if (Regex.IsMatch(line, @"\[Players:\w\]"))
            {
                while (queue.Any() && !string.IsNullOrEmpty(queue.Peek()))
                    AddPlayer(new Player(queue.Dequeue()));
            }

            else if (Regex.IsMatch(line, @"\[InfectedPlayers:\w\]"))
            {
                while (queue.Any() && !string.IsNullOrEmpty(queue.Peek()))
                    AddInfectedPlayer(new InfectedPlayer(queue.Dequeue()));
            }

            else if (Regex.IsMatch(line, @"\[Scoring:\]"))
                Scoring = new Scoring(queue.Dequeue());

            else if (Regex.IsMatch(line, @"\[PlayerNames:\]"))
            {
                while (queue.Any() && !string.IsNullOrEmpty(queue.Peek()))
                    PlayerNames.Add(new PlayerName(queue.Dequeue()));
            }
        }

        UpdatePlayerName();
        UpdateMapPeriod();
    }

    public GameRound? GameRound { get; set; }
    public List<Half> Halves { get; set; } = [];
    public Scoring? Scoring { get; set; }
    public List<PlayerName> PlayerNames { get; set; } = [];
    public List<PlayerName> TeamA { get; set; } = [];
    public List<PlayerName> TeamB { get; set; } = [];
    public DateTime? MapStart { get; set; }
    public DateTime? MapEnd { get; set; }
    public TimeSpan? MapElapsed => MapStart == null || MapEnd == null ? null : MapEnd - MapStart;

    /// <summary>
    ///     Whether the file has everything the plugin writes for a finished map: the game round, both halves with their
    ///     survivors and infected, the scoring and the names of the players. A file read after the first half is not complete.
    /// </summary>
    public bool IsComplete =>
        GameRound is { Round: > 0, TeamSize: > 0 }
        && !string.IsNullOrEmpty(GameRound.ConfigurationName)
        && !string.IsNullOrEmpty(GameRound.MapName)
        && Halves.Count == 2
        && Halves.All(half => half is { RoundHalf: not null, Progress: not null, Players.Count: > 0, InfectedPlayers.Count: > 0 })
        && Scoring is { TeamA: not null, TeamB: not null }
        && PlayerNames.Count > 0
        && TeamA.Count > 0
        && TeamB.Count > 0
        && MapStart != null
        && MapEnd != null;

    /// <summary>The half the team played as survivors.</summary>
    /// <param name="team">Letter of the team, as in <see cref="Teams" />.</param>
    public Half? HalfOf(char team)
    {
        return Halves.FirstOrDefault(half => half.RoundHalf?.Team == team);
    }

    /// <summary>The names of the survivors of the team, in the order of the <c>[PlayerNames:]</c> section.</summary>
    /// <param name="team">Letter of the team, as in <see cref="Teams" />.</param>
    public List<PlayerName> SurvivorsOf(char team)
    {
        var survivors = HalfOf(team)?.Players
            .Select(player => player.CommunityId)
            .Where(communityId => !string.IsNullOrEmpty(communityId))
            .ToHashSet();

        return survivors == null ? [] : [.. PlayerNames.Where(playerName => survivors.Contains(playerName.CommunityId))];
    }

    /// <summary>
    ///     Puts one Steam account in the place of another on one line of the file: a survivor or an infected of one half, for
    ///     a substitute who played it. Every number of the line changes owner. The new player is added to
    ///     <see cref="PlayerNames" /> when the file does not list them yet, because the names and the teams come from there.
    /// </summary>
    /// <param name="half">Position of the half in <see cref="Halves" />.</param>
    /// <param name="survivor">Whether the line is of a survivor; otherwise it is of an infected.</param>
    /// <param name="replaced">SteamID64 of the player on the line.</param>
    /// <param name="replacement">SteamID64 of the player who takes the line.</param>
    /// <param name="name">Name of the new player, used only when the file does not list them yet.</param>
    /// <returns><see langword="null" /> when the line changed; otherwise why nothing did.</returns>
    public ReplacePlayerError? ReplacePlayer(int half, bool survivor, long replaced, long replacement, string? name)
    {
        var steamId = SteamIdHelper.CommunityIdToSteamId(replacement) ?? throw new ArgumentOutOfRangeException(nameof(replacement), replacement, "Not a SteamID64.");

        if (half < 0 || half >= Halves.Count)
            return ReplacePlayerError.NotInHalf;

        var from = replaced.ToString(CultureInfo.InvariantCulture);
        var to = replacement.ToString(CultureInfo.InvariantCulture);
        var side = Halves[half].Side(survivor).ToList();

        var line = side.FirstOrDefault(player => player.CommunityId == from);
        if (line == null)
            return ReplacePlayerError.NotInHalf;

        if (side.Any(player => player.CommunityId == to))
            return ReplacePlayerError.AlreadyInHalf;

        var team = Halves[half].TeamOf(survivor);
        if (TeamsOf(to).Any(other => other != team))
            return ReplacePlayerError.OtherTeam;

        line.SteamId = steamId;

        if (PlayerNames.All(playerName => playerName.CommunityId != to))
        {
            var index = PlayerNames.Count == 0 ? 1 : PlayerNames.Max(playerName => playerName.Index) + 1;

            PlayerNames.Add(new PlayerName { Index = index, SteamId = steamId, Name = PlayerName.Clean(name) ?? to });
        }

        UpdatePlayerName();

        return null;
    }

    public static bool TryParse(string? content, out Statistics? statistics)
    {
        try
        {
            if (string.IsNullOrEmpty(content?.Trim()))
            {
                statistics = null;
                return false;
            }

            statistics = new Statistics(content);
            return true;
        }
        catch (Exception)
        {
            statistics = null;
            return false;
        }
    }

    private IEnumerable<char?> TeamsOf(string communityId)
    {
        foreach (var half in Halves)
        {
            if (half.Players.Any(player => player.CommunityId == communityId))
                yield return half.TeamOf(true);

            if (half.InfectedPlayers.Any(player => player.CommunityId == communityId))
                yield return half.TeamOf(false);
        }
    }

    private Half AddHalf()
    {
        var half = new Half();

        Halves.Add(half);

        return half;
    }

    private void AddRoundHalf(RoundHalf roundHalf)
    {
        var half = Halves.FirstOrDefault(f => f.RoundHalf == null) ?? AddHalf();

        half.RoundHalf = roundHalf;
    }

    private void AddProgress(Progress progress)
    {
        var half = Halves.FirstOrDefault(f => f.Progress == null) ?? AddHalf();

        half.Progress = progress;
    }

    private void AddPlayer(Player player)
    {
        var half = Halves.Last(f => f.RoundHalf != null);

        half.Players.Add(player);
    }

    private void AddInfectedPlayer(InfectedPlayer infectedPlayer)
    {
        var half = Halves.Last(f => f.RoundHalf != null);

        half.InfectedPlayers.Add(infectedPlayer);
    }

    private void UpdatePlayerName()
    {
        TeamA.Clear();
        TeamB.Clear();

        // A Steam account listed twice must not make the whole file unreadable: the first name wins.
        var names = PlayerNames
            .Where(p => !string.IsNullOrEmpty(p.CommunityId))
            .GroupBy(p => p.CommunityId!)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var half in Halves)
        {
            var team = half.Progress?.Team == 'A' ? TeamA : TeamB;

            foreach (var player in half.Players.Where(player => !string.IsNullOrEmpty(player.CommunityId) && names.ContainsKey(player.CommunityId)))
            {
                var playerName = names[player.CommunityId!];

                player.PlayerName = playerName.Name;
                team.Add(playerName);
            }

            foreach (var infectedPlayer in half.InfectedPlayers.Where(player => !string.IsNullOrEmpty(player.CommunityId) && names.ContainsKey(player.CommunityId)))
                infectedPlayer.PlayerName = names[infectedPlayer.CommunityId!].Name;
        }
    }

    private void UpdateMapPeriod()
    {
        MapStart = Halves
            .Select(h => h.RoundHalf?.StartTime)
            .Where(d => d != null)
            .DefaultIfEmpty(null)
            .Min();

        MapEnd = Halves
            .Select(h => h.RoundHalf?.EndTime)
            .Where(d => d != null)
            .DefaultIfEmpty(null)
            .Max();
    }

    public override string ToString()
    {
        var stringBuilder = new StringBuilder();

        if (GameRound != null)
        {
            stringBuilder.Append(CultureInfo.InvariantCulture, $"[Gameround:{GameRound.Round}]\n");
            stringBuilder.Append(CultureInfo.InvariantCulture, $"{GameRound}\n\n");
        }

        foreach (var half in Halves)
            stringBuilder.Append(half);

        if (Scoring != null)
        {
            stringBuilder.Append("[Scoring:]\n");
            stringBuilder.Append(CultureInfo.InvariantCulture, $"{Scoring}\n\n");
        }

        if (PlayerNames.Any())
        {
            stringBuilder.Append("[PlayerNames:]:\n");

            foreach (var playerName in PlayerNames)
                stringBuilder.Append(CultureInfo.InvariantCulture, $"{playerName}\n");

            stringBuilder.Append("\n");
        }

        return stringBuilder.ToString();
    }

    public class Half
    {
        public RoundHalf? RoundHalf { get; set; }
        public Progress? Progress { get; set; }
        public List<Player> Players { get; set; } = [];
        public List<InfectedPlayer> InfectedPlayers { get; set; } = [];

        /// <summary>The survivor with the most damage to special infected; <see langword="null" /> when nobody did any.</summary>
        public Player? MvpSiDamage => MvpsSiDamage.FirstOrDefault(player => player.SiDamage > 0);

        /// <summary>The survivor with the most common infected killed; <see langword="null" /> when nobody killed any.</summary>
        public Player? MvpCommon => MvpsCommon.FirstOrDefault(player => player.Common > 0);

        /// <summary>The survivor with the most friendly fire given; <see langword="null" /> when there was none.</summary>
        public Player? LvpFfGiven => LvpsFfGiven.FirstOrDefault(player => player.FfGiven > 0);

        public IEnumerable<Player> MvpsSiDamage => Players.OrderByDescending(o => o.SiDamage);
        public IEnumerable<Player> MvpsCommon => Players.OrderByDescending(o => o.Common);
        public IEnumerable<Player> LvpsFfGiven => Players.OrderByDescending(o => o.FfGiven);

        /// <summary>Whether no survivor was standing when the half ended.</summary>
        public bool SurvivorsWiped => Progress is { Survived: 0 };

        /// <summary>
        ///     The infected player who took the survivors down as Tank; <see langword="null" /> when it was not a Tank that
        ///     ended the half.
        /// </summary>
        /// <remarks>
        ///     The file has no field for it, so it is deduced. The plugin stops the Tank's clock when the Tank dies or, with a
        ///     Tank still up, at the end of the half, in the same instant it stops the half's clock. So a Tank that was alive
        ///     when the survivors went down ends in the same second as the half, and a Tank that died before ends earlier. The
        ///     wipe goes to the player with the most damage as Tank in the half: a Tank driven by a bot, or one that never hit
        ///     a survivor, gives none.
        /// </remarks>
        public InfectedPlayer? TankWipe => SurvivorsWiped && TankAliveAtTheEnd
            ? InfectedPlayers
                .Where(player => !string.IsNullOrEmpty(player.CommunityId) && player.DmgTankTotal > 0)
                .MaxBy(player => player.DmgTankTotal)
            : null;

        private bool TankAliveAtTheEnd => RoundHalf is { StartTimeTank: not null, EndTime: not null } && RoundHalf.StopTimeTank == RoundHalf.EndTime;

        // The survivors of a half are its team; the infected are the other one.
        internal char? TeamOf(bool survivor)
        {
            var team = RoundHalf?.Team ?? Progress?.Team;

            return survivor ? team : Teams.Opposite(team);
        }

        internal IEnumerable<SteamUser> Side(bool survivor)
        {
            return survivor ? Players : InfectedPlayers;
        }

        public override string ToString()
        {
            if (RoundHalf == null)
                return string.Empty;

            var stringBuilder = new StringBuilder();

            stringBuilder.Append(CultureInfo.InvariantCulture, $"[RoundHalf:{RoundHalf.Round}]\n");
            stringBuilder.Append(CultureInfo.InvariantCulture, $"{RoundHalf}\n\n");

            if (Progress != null)
            {
                stringBuilder.Append(CultureInfo.InvariantCulture, $"[Progress:{RoundHalf.Team}]\n");
                stringBuilder.Append(CultureInfo.InvariantCulture, $"{Progress}\n\n");
            }

            if (Players.Any())
            {
                stringBuilder.Append(CultureInfo.InvariantCulture, $"[Players:{RoundHalf.Team}]:\n");

                foreach (var player in Players)
                    stringBuilder.Append(CultureInfo.InvariantCulture, $"{player}\n");

                stringBuilder.Append("\n");
            }

            if (InfectedPlayers.Any())
            {
                stringBuilder.Append(CultureInfo.InvariantCulture, $"[InfectedPlayers:{RoundHalf.Team}]:\n");

                foreach (var infectedPlayer in InfectedPlayers)
                    stringBuilder.Append(CultureInfo.InvariantCulture, $"{infectedPlayer}\n");

                stringBuilder.Append("\n");
            }

            return stringBuilder.ToString();
        }
    }
}