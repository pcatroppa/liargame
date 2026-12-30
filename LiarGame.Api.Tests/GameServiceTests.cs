using Xunit;

namespace LiarGame.Api.Tests;

public sealed class GameServiceTests
{
    [Fact]
    public void Join_RejectsDuplicateNameCaseInsensitively()
    {
        var game = new GameService(new GameWordCatalog());

        game.Join("Alex", Guid.NewGuid().ToString("N"));

        Assert.Throws<GameRuleException>(() =>
            game.Join(" alex ", Guid.NewGuid().ToString("N")));
    }

    [Fact]
    public void StartRound_RequiresAtLeastTwoPlayers()
    {
        var game = new GameService(new GameWordCatalog());
        var alex = game.Join("Alex", Guid.NewGuid().ToString("N"));

        Assert.Throws<GameRuleException>(() => game.StartRound(alex.Token));
    }

    [Fact]
    public void StartRound_AssignsOneLiarAndSecretWordToInnocentPlayers()
    {
        var game = CreateGameWithThreePlayers(out var players);

        var snapshot = game.StartRound(players[0].Token);

        Assert.True(snapshot.RoundInProgress);
        Assert.Equal("Alex", snapshot.CaptainName);
        var assignments = players
            .Select(player => game.GetAssignment(player.Token))
            .ToArray();

        Assert.Single(assignments, assignment => assignment.IsLiar);
        Assert.Equal(2, assignments.Count(assignment => !assignment.IsLiar));
        Assert.All(assignments.Where(assignment => !assignment.IsLiar),
            assignment => Assert.False(string.IsNullOrWhiteSpace(assignment.Word)));
    }

    [Fact]
    public void RequestWordSkip_UsesStrictMajority()
    {
        var game = CreateGameWithThreePlayers(out var players);
        game.StartRound(players[0].Token);

        var firstRequest = game.RequestWordSkip(players[0].Token);
        Assert.Equal(1, firstRequest.WordSkipRequestCount);
        Assert.Equal(2, firstRequest.WordSkipRequestThreshold);
        Assert.Equal(0, firstRequest.WordVersion);

        var secondRequest = game.RequestWordSkip(players[1].Token);
        Assert.Equal(0, secondRequest.WordSkipRequestCount);
        Assert.Equal(1, secondRequest.WordVersion);
    }

    [Fact]
    public void CastVote_CatchesLiarWhenAllPlayersVoteForLiar()
    {
        var game = CreateGameWithThreePlayers(out var players);
        game.StartRound(players[0].Token);
        var liar = players.Single(player =>
            game.GetAssignment(player.Token).IsLiar);

        game.RequestVote(players[0].Token);
        game.RequestVote(players[1].Token);

        var snapshot = game.CastVote(players[0].Token, liar.Name);
        snapshot = game.CastVote(players[1].Token, liar.Name);
        snapshot = game.CastVote(players[2].Token, liar.Name);

        Assert.False(snapshot.RoundInProgress);
        Assert.Equal("liar-caught", snapshot.LastVoteResult?.Outcome);
        Assert.Equal(liar.Name, snapshot.LastVoteResult?.LiarName);
        Assert.False(string.IsNullOrWhiteSpace(snapshot.LastVoteResult?.Word));
    }

    [Fact]
    public void CastVote_ExpelsInnocentAndLeavesAtLeastTwoPlayers()
    {
        var game = CreateGameWithFourPlayers(out var players);
        game.StartRound(players[0].Token);
        var innocent = players.First(player =>
            !game.GetAssignment(player.Token).IsLiar);

        game.RequestVote(players[0].Token);
        game.RequestVote(players[1].Token);
        game.RequestVote(players[2].Token);

        var snapshot = game.CastVote(players[0].Token, innocent.Name);
        snapshot = game.CastVote(players[1].Token, innocent.Name);
        snapshot = game.CastVote(players[2].Token, innocent.Name);
        snapshot = game.CastVote(players[3].Token, innocent.Name);

        Assert.True(snapshot.RoundInProgress);
        Assert.Equal("innocent-expelled", snapshot.LastVoteResult?.Outcome);
        Assert.Contains(innocent.Name, snapshot.EliminatedPlayers);
        Assert.Equal(3, snapshot.Players.Count - snapshot.EliminatedPlayers.Count);
    }

    [Fact]
    public void CastVote_TieExpelsNobody()
    {
        var game = CreateGameWithThreePlayers(out var players);
        game.StartRound(players[0].Token);

        game.RequestVote(players[0].Token);
        game.RequestVote(players[1].Token);

        game.CastVote(players[0].Token, players[0].Name);
        game.CastVote(players[1].Token, players[1].Name);
        var snapshot = game.CastVote(players[2].Token, players[2].Name);

        Assert.True(snapshot.RoundInProgress);
        Assert.Equal("tie", snapshot.LastVoteResult?.Outcome);
        Assert.Equal(3, snapshot.LastVoteResult?.TiedPlayerNames.Count);
        Assert.Empty(snapshot.EliminatedPlayers);
    }

    [Fact]
    public void Leave_EndsCurrentRound()
    {
        var game = CreateGameWithThreePlayers(out var players);
        game.StartRound(players[0].Token);

        var snapshot = game.Leave(players[1].Token);

        Assert.False(snapshot.RoundInProgress);
        Assert.DoesNotContain("Blair", snapshot.Players);
    }

    private static GameService CreateGameWithThreePlayers(out JoinResult[] players)
    {
        var game = new GameService(new GameWordCatalog());
        players =
        [
            game.Join("Alex", Guid.NewGuid().ToString("N")),
            game.Join("Blair", Guid.NewGuid().ToString("N")),
            game.Join("Casey", Guid.NewGuid().ToString("N"))
        ];
        return game;
    }

    private static GameService CreateGameWithFourPlayers(out JoinResult[] players)
    {
        var game = new GameService(new GameWordCatalog());
        players =
        [
            game.Join("Alex", Guid.NewGuid().ToString("N")),
            game.Join("Blair", Guid.NewGuid().ToString("N")),
            game.Join("Casey", Guid.NewGuid().ToString("N")),
            game.Join("Drew", Guid.NewGuid().ToString("N"))
        ];
        return game;
    }
}
