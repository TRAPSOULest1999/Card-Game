namespace CardGame.Application.UseCases.Games.ListGames;

public sealed record GameSummary(
    Guid GameId,
    DateTimeOffset CreatedAt
);