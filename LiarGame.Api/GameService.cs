namespace LiarGame.Api;

public sealed class GameService
{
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

    public JoinResult Join(string name)
    {
        var cleanName = name.Trim();
        if (cleanName.Length is < 1 or > 24)
        {
            throw new GameRuleException("Name must be between 1 and 24 characters.");
        }

        lock (_gate)
        {
            if (_roundInProgress)
            {
                throw new GameRuleException("A round is in progress. Join after the captain ends it.");
            }

            if (_players.Any(player => string.Equals(player.Name, cleanName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That name is already in this game. Choose another.");
            }

            var token = Guid.NewGuid().ToString("N");
            _players.Add(new Player(token, cleanName));
            return new JoinResult(token, cleanName);
        }
    }

    public GameSnapshot GetSnapshot()
    {
        lock (_gate)
        {
            return new GameSnapshot(
                _roundNumber,
                _roundInProgress,
                _captainName,
                _players.Select(player => player.Name).ToArray(),
                _words.Count);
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
            FindPlayer(token);
            if (!_roundInProgress)
            {
                throw new GameRuleException("There is no round in progress.");
            }

            if (!string.Equals(token, _captainToken, StringComparison.Ordinal))
            {
                throw new GameRuleException("Only the captain can end the round.");
            }

            _roundInProgress = false;
            _word = null;
            _liarToken = null;
            _captainToken = null;
            _captainName = null;
            return CreateSnapshot();
        }
    }

    public PlayerAssignment GetAssignment(string token)
    {
        lock (_gate)
        {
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

    private GameSnapshot CreateSnapshot() =>
        new(_roundNumber, _roundInProgress, _captainName, _players.Select(player => player.Name).ToArray(), _words.Count);

    private sealed record Player(string Token, string Name);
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
