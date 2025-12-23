namespace CardGame.Application.UseCases.Games.CreateGame;

public sealed record CreateGameCommand(IReadOnlyList<string>? PlayerNames);