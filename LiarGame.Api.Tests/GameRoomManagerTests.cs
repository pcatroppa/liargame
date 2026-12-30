using Xunit;

namespace LiarGame.Api.Tests;

public sealed class GameRoomManagerTests
{
    [Fact]
    public void JoinOrCreate_NormalizesRoomCodeAndRejoinsSameDevice()
    {
        var rooms = new GameRoomManager(new GameWordCatalog());
        var deviceId = Guid.NewGuid().ToString("N");

        var first = rooms.JoinOrCreateRoom(" abc123 ", "Alex", deviceId);
        var second = rooms.JoinOrCreateRoom("ABC123", "Changed Name", deviceId);
        var snapshot = rooms.GetRoom("abc123").GetSnapshot();

        Assert.Equal("ABC123", first.RoomCode);
        Assert.Equal("Alex", first.Name);
        Assert.Equal(first.Token, second.Token);
        Assert.Single(snapshot.Players);
        Assert.Equal("Alex", snapshot.Players[0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("room with spaces")]
    [InlineData("room-code")]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZABCDEFG")]
    public void JoinOrCreate_RejectsInvalidRoomCode(string roomCode)
    {
        var rooms = new GameRoomManager(new GameWordCatalog());

        Assert.Throws<GameRuleException>(() =>
            rooms.JoinOrCreateRoom(roomCode, "Alex", Guid.NewGuid().ToString("N")));
    }

    [Fact]
    public void GetRoom_RejectsUnknownRoom()
    {
        var rooms = new GameRoomManager(new GameWordCatalog());

        Assert.Throws<GameRuleException>(() => rooms.GetRoom("UNKNOWN"));
    }
}
