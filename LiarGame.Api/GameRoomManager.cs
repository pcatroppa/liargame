namespace LiarGame.Api;

public sealed class GameRoomManager(GameWordCatalog wordCatalog)
{
    private const int MaxRoomCodeLength = 32;
    private static readonly TimeSpan RoomIdleTimeout = TimeSpan.FromHours(24);

    private readonly object _gate = new();
    private readonly Dictionary<string, RoomEntry> _rooms = new(StringComparer.Ordinal);

    public RoomSession JoinOrCreateRoom(string roomCode, string name, string deviceId)
    {
        var normalizedCode = NormalizeRoomCode(roomCode);
        var now = DateTimeOffset.UtcNow;

        lock (_gate)
        {
            RemoveExpiredRooms(now);
            if (!_rooms.TryGetValue(normalizedCode, out var room))
            {
                room = new RoomEntry(new GameService(wordCatalog), now);
                var firstPlayer = room.Game.Join(name, deviceId);
                _rooms.Add(normalizedCode, room);
                return new RoomSession(normalizedCode, firstPlayer.Token, firstPlayer.Name);
            }

            room.LastAccessedAt = now;
            var player = room.Game.Join(name, deviceId);
            return new RoomSession(normalizedCode, player.Token, player.Name);
        }
    }

    public GameService GetRoom(string roomCode)
    {
        var normalizedCode = NormalizeRoomCode(roomCode);
        var now = DateTimeOffset.UtcNow;

        lock (_gate)
        {
            RemoveExpiredRooms(now);
            if (!_rooms.TryGetValue(normalizedCode, out var room))
            {
                throw new GameRuleException("Room not found. Check the code and try again.");
            }

            room.LastAccessedAt = now;
            return room.Game;
        }
    }

    private void RemoveExpiredRooms(DateTimeOffset now)
    {
        foreach (var roomCode in _rooms
            .Where(entry => now - entry.Value.LastAccessedAt >= RoomIdleTimeout)
            .Select(entry => entry.Key)
            .ToArray())
        {
            _rooms.Remove(roomCode);
        }
    }

    private static string NormalizeRoomCode(string roomCode)
    {
        var normalizedCode = roomCode.Trim().ToUpperInvariant();
        if (normalizedCode.Length is < 1 or > MaxRoomCodeLength ||
            normalizedCode.Any(character => !char.IsAsciiLetterOrDigit(character)))
        {
            throw new GameRuleException($"Room code must be 1 to {MaxRoomCodeLength} letters or numbers.");
        }

        return normalizedCode;
    }

    private sealed class RoomEntry(GameService game, DateTimeOffset lastAccessedAt)
    {
        public GameService Game { get; } = game;
        public DateTimeOffset LastAccessedAt { get; set; } = lastAccessedAt;
    }
}

public sealed record RoomSession(string RoomCode, string Token, string Name);
