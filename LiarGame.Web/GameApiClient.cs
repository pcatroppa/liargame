using System.Net.Http.Json;

namespace LiarGame.Web;

public sealed class GameApiClient(HttpClient http)
{
    public Task<RoomSession?> JoinRoomAsync(
        string roomCode,
        string name,
        string deviceId,
        CancellationToken cancellationToken = default) =>
        PostAsync<RoomSession>($"api/rooms/{Uri.EscapeDataString(roomCode)}/players", new JoinRequest(name, deviceId), cancellationToken);

    public Task<GameSnapshot?> GetGameAsync(string roomCode, CancellationToken cancellationToken = default) =>
        http.GetFromJsonAsync<GameSnapshot>(GamePath(roomCode), cancellationToken);

    public Task HeartbeatAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostWithoutResponseAsync(GamePath(roomCode, "/players/heartbeat"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> LeaveAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/players/leave"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> StartRoundAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/rounds"), new PlayerSession(token), cancellationToken);

    public Task<PlayerAssignment?> GetAssignmentAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<PlayerAssignment>(GamePath(roomCode, "/assignment"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> SubmitClueAsync(string roomCode, string token, string clue, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/turns"), new ClueSubmission(token, clue), cancellationToken);

    public Task<PlayerGameStatus?> GetPlayerStatusAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<PlayerGameStatus>(GamePath(roomCode, "/player-status"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> RequestVoteAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/vote-request"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> RequestWordSkipAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/word-skip"), new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> CastVoteAsync(string roomCode, string token, string playerName, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/votes"), new VoteCastRequest(token, playerName), cancellationToken);

    public Task<GameSnapshot?> UndoVoteAsync(string roomCode, string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>(GamePath(roomCode, "/votes/undo"), new PlayerSession(token), cancellationToken);

    private static string GamePath(string roomCode, string suffix = "") =>
        $"api/rooms/{Uri.EscapeDataString(roomCode)}/game{suffix}";

    private async Task<T?> PostAsync<T>(string path, object payload, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync(path, payload, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        }

        await ThrowForErrorAsync(response, cancellationToken);
        return default;
    }

    private async Task PostWithoutResponseAsync(string path, object payload, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync(path, payload, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            await ThrowForErrorAsync(response, cancellationToken);
        }
    }

    private static async Task ThrowForErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadFromJsonAsync<ApiError>(cancellationToken);
        throw new HttpRequestException(body?.Message ?? $"The game service returned {(int)response.StatusCode}.");
    }

    private sealed record ApiError(string? Message);
    private sealed record JoinRequest(string Name, string DeviceId);
    private sealed record PlayerSession(string Token);
    private sealed record ClueSubmission(string Token, string Clue);
    private sealed record VoteCastRequest(string Token, string PlayerName);
}

public sealed record RoomSession(string RoomCode, string Token, string Name);

public sealed record GameSnapshot(
    int RoundNumber,
    bool RoundInProgress,
    string? CaptainName,
    string? FirstPlayerName,
    string? CurrentTurnPlayerName,
    int PassesSinceLastVote,
    IReadOnlyList<ClueEntry> ClueHistory,
    IReadOnlyList<string> Players,
    int WordCount,
    bool VoteInProgress,
    bool CanVoteToSkipWord,
    int WordSkipRequestCount,
    int WordSkipRequestThreshold,
    int WordVersion,
    int VoteRequestCount,
    int VoteRequestThreshold,
    int VotesCastCount,
    IReadOnlyList<VoteTally> VoteTallies,
    IReadOnlyList<string> EliminatedPlayers,
    VoteResult? LastVoteResult);

public sealed record ClueEntry(int TurnNumber, string PlayerName, string Clue);

public sealed record VoteTally(string PlayerName, int VotesReceived, bool HasVoted);

public sealed record PlayerAssignment(
    string PlayerName,
    bool IsLiar,
    string? Word,
    int RoundNumber,
    string CaptainName,
    bool IsFirstPlayer,
    string? Hint);

public sealed record PlayerGameStatus(
    bool HasRequestedVote,
    bool HasVoted,
    bool IsEliminated,
    bool HasRequestedWordSkip);

public sealed record VoteResult(
    string Outcome,
    string? PlayerName,
    IReadOnlyList<string> TiedPlayerNames,
    string? Word,
    string? LiarName);
