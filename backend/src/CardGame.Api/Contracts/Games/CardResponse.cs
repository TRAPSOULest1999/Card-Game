namespace CardGame.Api.Contracts.Games;

public sealed record CardResponse(
    string Rank,
    string Suit,
    int Value,
    int DeckId
);