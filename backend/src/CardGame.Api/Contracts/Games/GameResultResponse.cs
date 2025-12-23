namespace CardGame.Api.Contracts.Games;

public sealed record GameResultResponse(
    Guid GameId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<PlayerResultResponse> Players,
    IReadOnlyList<Guid> WinnerPlayerIds,
    bool TieBreakOccurred
);