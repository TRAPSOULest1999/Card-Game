namespace CardGame.Application.UseCases.Games.ListGames;

public sealed record PagedGamesResult(
    IReadOnlyList<GameSummary> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);