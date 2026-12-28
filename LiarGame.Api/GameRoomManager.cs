using System.Security.Cryptography;

namespace LiarGame.Api;

public sealed class GameRoomManager(GameWordCatalog wordCatalog)
{
    private const int RoomCodeLength = 6;
    private const string RoomCodeAlphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
    private static readonly TimeSpan RoomIdleTimeout = TimeSpan.FromHours(24);

    private readonly object _gate = new();
    private readonly Dictionary<string, RoomEntry> _rooms = new(StringComparer.Ordinal);

    public RoomSession CreateRoom(string name, string deviceId)
    {
        var game = new GameService(wordCatalog);
        var player = game.Join(name, deviceId);
        var now = DateTimeOffset.UtcNow;

        lock (_gate)
        {
            RemoveExpiredRooms(now);
            string roomCode;
            do
            {
                roomCode = CreateRoomCode();
            }
            while (_rooms.ContainsKey(roomCode));

            _rooms.Add(roomCode, new RoomEntry(game, now));
            return new RoomSession(roomCode, player.Token, player.Name);
        }
    }

    public RoomSession JoinRoom(string roomCode, string name, string deviceId)
    {
        var normalizedCode = NormalizeRoomCode(roomCode);
        var game = GetRoom(normalizedCode);
        var player = game.Join(name, deviceId);
        return new RoomSession(normalizedCode, player.Token, player.Name);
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
        if (normalizedCode.Length != RoomCodeLength ||
            normalizedCode.Any(character => RoomCodeAlphabet.IndexOf(character) < 0))
        {
            throw new GameRuleException("Room not found. Check the code and try again.");
        }

        return normalizedCode;
    }

    private static string CreateRoomCode()
    {
        Span<char> code = stackalloc char[RoomCodeLength];
        for (var index = 0; index < code.Length; index++)
        {
            code[index] = RoomCodeAlphabet[RandomNumberGenerator.GetInt32(RoomCodeAlphabet.Length)];
        }

        return new string(code);
    }

    private sealed class RoomEntry(GameService game, DateTimeOffset lastAccessedAt)
    {
        public GameService Game { get; } = game;
        public DateTimeOffset LastAccessedAt { get; set; } = lastAccessedAt;
    }
}

public sealed record RoomSession(string RoomCode, string Token, string Name);
