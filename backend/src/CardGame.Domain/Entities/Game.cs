using CardGame.Domain.Enums;

namespace CardGame.Domain.Entities;

public sealed class Game
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public GameStatus Status { get; private set; } = GameStatus.Created;

    public List<Player> Players { get; private set; } = new();

    public void Complete() => Status = GameStatus.Completed;

    public static Game CreateWithSixPlayers(IReadOnlyList<string>? playerNames = null)
    {
        var game = new Game();

        for (int seat = 1; seat <= 6; seat++)
        {
            var name = (playerNames is { Count: 6 }) ? playerNames[seat - 1] : $"Player {seat}";
            game.Players.Add(Player.Create(game.Id, seat, name));
        }

        return game;
    }
}