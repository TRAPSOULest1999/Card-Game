namespace CardGame.Api.Contracts.Games;

public sealed record PlayerResultResponse(
    Guid PlayerId,
    int Seat,
    string Name,
    IReadOnlyList<CardResponse> Cards,
    int HandSum,
    long? SuitProduct,
    bool TieBreakerApplied,
    bool IsWinner
);