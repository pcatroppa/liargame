using System.Net.Http.Json;

namespace LiarGame.Web;

public sealed class GameApiClient(HttpClient http)
{
    public Task<GameSnapshot?> GetGameAsync(CancellationToken cancellationToken = default) =>
        http.GetFromJsonAsync<GameSnapshot>("api/game", cancellationToken);

    public Task<JoinResult?> JoinAsync(string name, string deviceId, CancellationToken cancellationToken = default) =>
        PostAsync<JoinResult>("api/game/players", new JoinRequest(name, deviceId), cancellationToken);

    public Task HeartbeatAsync(string token, CancellationToken cancellationToken = default) =>
        PostWithoutResponseAsync("api/game/players/heartbeat", new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> LeaveAsync(string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>("api/game/players/leave", new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> StartRoundAsync(string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>("api/game/rounds", new PlayerSession(token), cancellationToken);

    public Task<GameSnapshot?> EndRoundAsync(string token, CancellationToken cancellationToken = default) =>
        PostAsync<GameSnapshot>("api/game/rounds/finish", new PlayerSession(token), cancellationToken);

    public Task<PlayerAssignment?> GetAssignmentAsync(string token, CancellationToken cancellationToken = default) =>
        PostAsync<PlayerAssignment>("api/game/assignment", new PlayerSession(token), cancellationToken);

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
}

public sealed record JoinResult(string Token, string Name);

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
