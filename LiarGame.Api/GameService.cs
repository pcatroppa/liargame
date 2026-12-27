namespace LiarGame.Api;

public sealed class GameService
{
    private static readonly TimeSpan PlayerInactivityTimeout = TimeSpan.FromMinutes(15);

    private static readonly WordHint[] StarterWords =
    [
        new("Airport", "travel"),
        new("Bicycle", "pedal"),
        new("Campfire", "smoke"),
        new("Coconut", "tropical"),
        new("Dinosaur", "fossil"),
        new("Elevator", "buttons"),
        new("Fireworks", "celebration"),
        new("Guitar", "strings"),
        new("Hammock", "swing"),
        new("Ice cream", "summer"),
        new("Jellyfish", "ocean"),
        new("Kangaroo", "pouch"),
        new("Lighthouse", "coast"),
        new("Mermaid", "water"),
        new("Notebook", "pages"),
        new("Octopus", "tentacles"),
        new("Pancakes", "syrup"),
        new("Rainbow", "colors"),
        new("Sunglasses", "sun"),
        new("Telescope", "stars"),
        new("Umbrella", "rain"),
        new("Volcano", "lava"),
        new("Waterfall", "rocks"),
        new("Yogurt", "breakfast")
    ];

    private readonly object _gate = new();
    private readonly List<Player> _players = [];
    private readonly List<WordHint> _words = [.. StarterWords];
    private int _roundNumber;
    private string? _captainToken;
    private string? _captainName;
    private string? _firstPlayerToken;
    private string? _firstPlayerName;
    private string? _word;
    private string? _liarToken;
    private string? _liarHint;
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
            return _words.Select(entry => entry.Word).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        }
    }

    public WordHint AddWord(string word, string hint)
    {
        var cleanWord = word.Trim();
        if (cleanWord.Length is < 1 or > 40)
        {
            throw new GameRuleException("Word must be between 1 and 40 characters.");
        }

        var cleanHint = hint.Trim();
        if (cleanHint.Length is < 1 or > 40)
        {
            throw new GameRuleException("Hint must be between 1 and 40 characters.");
        }

        lock (_gate)
        {
            if (_words.Any(entry => string.Equals(entry.Word, cleanWord, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That word is already in the list.");
            }

            var entry = new WordHint(cleanWord, cleanHint);
            _words.Add(entry);
            return entry;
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

            var selectedWord = _words[Random.Shared.Next(_words.Count)];
            _word = selectedWord.Word;
            _liarHint = selectedWord.Hint;
            _liarToken = _players[Random.Shared.Next(_players.Count)].Token;
            _captainToken = captain.Token;
            _captainName = captain.Name;
            var firstPlayer = _players[Random.Shared.Next(_players.Count)];
            _firstPlayerToken = firstPlayer.Token;
            _firstPlayerName = firstPlayer.Name;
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
            var isFirstPlayer = string.Equals(token, _firstPlayerToken, StringComparison.Ordinal);
            return new PlayerAssignment(
                player.Name,
                isLiar,
                isLiar ? null : _word,
                _roundNumber,
                _captainName!,
                isFirstPlayer,
                isLiar && isFirstPlayer ? _liarHint : null);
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
        _liarHint = null;
        _captainToken = null;
        _captainName = null;
        _firstPlayerToken = null;
        _firstPlayerName = null;
    }

    private GameSnapshot CreateSnapshot() =>
        new(
            _roundNumber,
            _roundInProgress,
            _captainName,
            _firstPlayerName,
            _players.Select(player => player.Name).ToArray(),
            _words.Count);

    private sealed record Player(string Token, string Name, string DeviceId, DateTimeOffset LastSeenAt);
}

public sealed class GameRuleException(string message) : Exception(message);

public sealed record JoinResult(string Token, string Name);

public sealed record WordHint(string Word, string Hint);

public sealed record GameSnapshot(
    int RoundNumber,
    bool RoundInProgress,
    string? CaptainName,
    string? FirstPlayerName,
    IReadOnlyList<string> Players,
    int WordCount);

public sealed record PlayerAssignment(
    string PlayerName,
    bool IsLiar,
    string? Word,
    int RoundNumber,
    string CaptainName,
    bool IsFirstPlayer,
    string? Hint);
