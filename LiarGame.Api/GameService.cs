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
    private readonly HashSet<string> _eliminatedTokens = new(StringComparer.Ordinal);
    private readonly HashSet<string> _voteRequests = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _votes = new(StringComparer.Ordinal);
    private int _roundNumber;
    private string? _captainToken;
    private string? _captainName;
    private string? _firstPlayerToken;
    private string? _firstPlayerName;
    private string? _word;
    private string? _liarToken;
    private string? _liarHint;
    private VoteResult? _lastVoteResult;
    private bool _roundInProgress;
    private bool _voteInProgress;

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
            _eliminatedTokens.Clear();
            _voteRequests.Clear();
            _votes.Clear();
            _lastVoteResult = null;
            _voteInProgress = false;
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

            if (_voteInProgress)
            {
                throw new GameRuleException("Secrets are hidden while voting.");
            }

            if (_eliminatedTokens.Contains(token))
            {
                throw new GameRuleException("You were expelled from this round.");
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

    public GameSnapshot RequestVote(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (_voteInProgress)
            {
                throw new GameRuleException("Voting is already in progress.");
            }

            var eligiblePlayers = GetEligiblePlayers();
            if (eligiblePlayers.Length < 2)
            {
                throw new GameRuleException("At least two active players are needed to vote.");
            }

            _voteRequests.Add(token);
            var majority = eligiblePlayers.Length / 2 + 1;
            if (_voteRequests.Count >= majority)
            {
                _voteInProgress = true;
                _voteRequests.Clear();
                _votes.Clear();
                _lastVoteResult = null;
            }

            return CreateSnapshot();
        }
    }

    public GameSnapshot CastVote(string token, string targetName)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            var voter = FindPlayer(token);
            EnsureEligibleVoter(token);

            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!_voteInProgress)
            {
                throw new GameRuleException("Voting has not started.");
            }

            if (_votes.ContainsKey(token))
            {
                throw new GameRuleException("You have already voted.");
            }

            var cleanTargetName = targetName.Trim();
            var target = _players.FirstOrDefault(player =>
                string.Equals(player.Name, cleanTargetName, StringComparison.OrdinalIgnoreCase));
            if (target is null || _eliminatedTokens.Contains(target.Token))
            {
                throw new GameRuleException("Choose a player who is still in this round.");
            }

            _votes.Add(voter.Token, target.Token);
            var eligiblePlayers = GetEligiblePlayers();
            if (_votes.Count < eligiblePlayers.Length)
            {
                return CreateSnapshot();
            }

            var voteCounts = _votes.Values
                .GroupBy(targetToken => targetToken, StringComparer.Ordinal)
                .Select(group => new { TargetToken = group.Key, Count = group.Count() })
                .ToArray();
            var highestVoteCount = voteCounts.Max(result => result.Count);
            var leadingTokens = voteCounts
                .Where(result => result.Count == highestVoteCount)
                .Select(result => result.TargetToken)
                .ToArray();

            _voteInProgress = false;
            _voteRequests.Clear();
            _votes.Clear();

            if (leadingTokens.Length > 1)
            {
                var tiedPlayerNames = leadingTokens
                    .Select(targetToken => FindPlayer(targetToken).Name)
                    .ToArray();
                _lastVoteResult = new VoteResult("tie", null, tiedPlayerNames, null, null);
                return CreateSnapshot();
            }

            var selectedPlayer = FindPlayer(leadingTokens[0]);
            if (string.Equals(selectedPlayer.Token, _liarToken, StringComparison.Ordinal))
            {
                var result = new VoteResult("liar-caught", selectedPlayer.Name, [], _word, selectedPlayer.Name);
                EndCurrentRound();
                _lastVoteResult = result;
                return CreateSnapshot();
            }

            _eliminatedTokens.Add(selectedPlayer.Token);
            _lastVoteResult = new VoteResult("innocent-expelled", selectedPlayer.Name, [], null, null);
            return CreateSnapshot();
        }
    }

    public PlayerGameStatus GetPlayerStatus(string token)
    {
        lock (_gate)
        {
            RemoveInactivePlayers();
            FindPlayer(token);
            return new PlayerGameStatus(
                _roundInProgress && _voteRequests.Contains(token),
                _roundInProgress && _votes.ContainsKey(token),
                _roundInProgress && _eliminatedTokens.Contains(token));
        }
    }

    private Player FindPlayer(string token) =>
        _players.FirstOrDefault(player => string.Equals(player.Token, token, StringComparison.Ordinal))
        ?? throw new GameRuleException("Player session not found. Join the game again.");

    private void EnsureEligibleVoter(string token)
    {
        if (_eliminatedTokens.Contains(token))
        {
            throw new GameRuleException("You were expelled from this round.");
        }
    }

    private Player[] GetEligiblePlayers() =>
        _players.Where(player => !_eliminatedTokens.Contains(player.Token)).ToArray();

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
        _eliminatedTokens.Clear();
        _voteRequests.Clear();
        _votes.Clear();
        _voteInProgress = false;
        _lastVoteResult = null;
    }

    private GameSnapshot CreateSnapshot()
    {
        var eligiblePlayerCount = _roundInProgress ? GetEligiblePlayers().Length : 0;
        var voteRequestThreshold = eligiblePlayerCount == 0 ? 0 : eligiblePlayerCount / 2 + 1;
        return new GameSnapshot(
            _roundNumber,
            _roundInProgress,
            _captainName,
            _firstPlayerName,
            _players.Select(player => player.Name).ToArray(),
            _words.Count,
            _voteInProgress,
            _voteRequests.Count,
            voteRequestThreshold,
            _votes.Count,
            _players
                .Where(player => _eliminatedTokens.Contains(player.Token))
                .Select(player => player.Name)
                .ToArray(),
            _lastVoteResult);
    }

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
    int WordCount,
    bool VoteInProgress,
    int VoteRequestCount,
    int VoteRequestThreshold,
    int VotesCastCount,
    IReadOnlyList<string> EliminatedPlayers,
    VoteResult? LastVoteResult);

public sealed record VoteResult(
    string Outcome,
    string? PlayerName,
    IReadOnlyList<string> TiedPlayerNames,
    string? Word,
    string? LiarName);

public sealed record PlayerGameStatus(
    bool HasRequestedVote,
    bool HasVoted,
    bool IsEliminated);

public sealed record PlayerAssignment(
    string PlayerName,
    bool IsLiar,
    string? Word,
    int RoundNumber,
    string CaptainName,
    bool IsFirstPlayer,
    string? Hint);
