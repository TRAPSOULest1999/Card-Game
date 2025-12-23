namespace CardGame.Api.Contracts.Games;

public sealed record GameSummaryResponse(
    Guid GameId,
    DateTimeOffset CreatedAt
);

public sealed record PagedGamesResponse(
    IReadOnlyList<GameSummaryResponse> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);