namespace LiarGame.Api;

public sealed class GameService
{
    private static readonly TimeSpan PlayerInactivityTimeout = TimeSpan.FromMinutes(15);

    private static readonly string[] StarterWords =
    [
        "Airport", "Bicycle", "Campfire", "Coconut", "Dinosaur", "Elevator",
        "Fireworks", "Guitar", "Hammock", "Ice cream", "Jellyfish", "Kangaroo",
        "Lighthouse", "Mermaid", "Notebook", "Octopus", "Pancakes", "Rainbow",
        "Sunglasses", "Telescope", "Umbrella", "Volcano", "Waterfall", "Yogurt"
    ];

    private readonly object _gate = new();
    private readonly List<Player> _players = [];
    private readonly List<string> _words = [.. StarterWords];
    private int _roundNumber;
    private string? _captainToken;
    private string? _captainName;
    private string? _word;
    private string? _liarToken;
    private bool _roundInProgress;

    public JoinResult Join(string name, string deviceId)
    {
        var cleanName = name.Trim();
        if (cleanName.Length is < 1 or > 24)
        {
            throw new GameRuleException("Name must be between 1 and 24 characters.");
        }

        if (!Guid.TryParseExact(deviceId, "N", out _))
        {
            throw new GameRuleException("Device session is invalid. Reload the page and try again.");
        }

        lock (_gate)
        {
            RemoveInactivePlayers();

            var existingPlayerIndex = _players.FindIndex(player =>
                string.Equals(player.DeviceId, deviceId, StringComparison.Ordinal));
            if (existingPlayerIndex >= 0)
            {
                var existingPlayer = _players[existingPlayerIndex] with { LastSeenAt = DateTimeOffset.UtcNow };
                _players[existingPlayerIndex] = existingPlayer;
                return new JoinResult(existingPlayer.Token, existingPlayer.Name);
            }

            if (_roundInProgress)
            {
                throw new GameRuleException("A round is in progress. Join after the captain ends it.");
            }

            if (_players.Any(player => string.Equals(player.Name, cleanName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That name is already in this game. Choose another.");
            }

            var token = Guid.NewGuid().ToString("N");
            _players.Add(new Player(token, cleanName, deviceId, DateTimeOffset.UtcNow));
            return new JoinResult(token, cleanName);
        }
    }

    public GameSnapshot GetSnapshot()
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            return CreateSnapshot();
        }
    }

    public void Heartbeat(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            var index = _players.IndexOf(player);
            _players[index] = player with { LastSeenAt = DateTimeOffset.UtcNow };
        }
    }

    public GameSnapshot Leave(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            if (_roundInProgress)
            {
                EndCurrentRound();
            }

            _players.Remove(player);
            return CreateSnapshot();
        }
    }

    public IReadOnlyList<string> GetWords()
    {
        lock (_gate)
        {
            return _words.Order(StringComparer.OrdinalIgnoreCase).ToArray();
        }
    }

    public string AddWord(string word)
    {
        var cleanWord = word.Trim();
        if (cleanWord.Length is < 1 or > 40)
        {
            throw new GameRuleException("Word must be between 1 and 40 characters.");
        }

        lock (_gate)
        {
            if (_words.Contains(cleanWord, StringComparer.OrdinalIgnoreCase))
            {
                throw new GameRuleException("That word is already in the list.");
            }

            _words.Add(cleanWord);
            return cleanWord;
        }
    }

    public GameSnapshot StartRound(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            if (_roundInProgress)
            {
                throw new GameRuleException("End the current round before starting another.");
            }

            var captain = FindPlayer(token);
            if (_players.Count < 2)
            {
                throw new GameRuleException("At least two players must join before starting.");
            }

            _word = _words[Random.Shared.Next(_words.Count)];
            _liarToken = _players[Random.Shared.Next(_players.Count)].Token;
            _captainToken = captain.Token;
            _captainName = captain.Name;
            _roundNumber++;
            _roundInProgress = true;
            return CreateSnapshot();
        }
    }

    public GameSnapshot EndRound(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!string.Equals(token, _captainToken, StringComparison.Ordinal))
            {
                throw new GameRuleException("Only the captain can end the round.");
            }

            EndCurrentRound();
            return CreateSnapshot();
        }
    }

    public PlayerAssignment GetAssignment(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var player = FindPlayer(token);
            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            var isLiar = string.Equals(token, _liarToken, StringComparison.Ordinal);
            return new PlayerAssignment(
                player.Name,
                isLiar,
                isLiar ? null : _word,
                _roundNumber,
                _captainName!);
        }
    }

    private Player FindPlayer(string token) =>
        _players.FirstOrDefault(player => string.Equals(player.Token, token, StringComparison.Ordinal))
        ?? throw new GameRuleException("Player session not found. Join the game again.");

    private void RemoveInactivePlayers()
    {
        var cutoff = DateTimeOffset.UtcNow - PlayerInactivityTimeout;
        var inactivePlayers = _players
            .Where(player => player.LastSeenAt < cutoff)
            .ToArray();

        if (inactivePlayers.Length == 0)
        {
            return;
        }

        if (_roundInProgress)
        {
            EndCurrentRound();
        }

        foreach (var player in inactivePlayers)
        {
            _players.Remove(player);
        }
    }

    private void EndCurrentRound()
    {
        _roundInProgress = false;
        _word = null;
        _liarToken = null;
        _captainToken = null;
        _captainName = null;
    }

    private GameSnapshot CreateSnapshot() =>
        new(_roundNumber, _roundInProgress, _captainName, _players.Select(player => player.Name).ToArray(), _words.Count);

    private sealed record Player(string Token, string Name, string DeviceId, DateTimeOffset LastSeenAt);
}

public sealed class GameRuleException(string message) : Exception(message);

public sealed record JoinResult(string Token, string Name);

public sealed record GameSnapshot(
    int RoundNumber,
    bool RoundInProgress,
    string? CaptainName,
    IReadOnlyList<string> Players,
    int WordCount);

public sealed record PlayerAssignment(
    string PlayerName,
    bool IsLiar,
    string? Word,
    int RoundNumber,
    string CaptainName);
