using CardGame.Domain.Enums;

namespace CardGame.Domain.Entities;

public sealed class Card
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PlayerId { get; private set; }

    public Rank Rank { get; private set; }
    public Suit Suit { get; private set; }

    public int Value { get; private set; }
    public int DeckId { get; private set; } // 1 or 2

    private Card() { }

    public static Card Create(Guid playerId, Rank rank, Suit suit, int deckId)
    {
        if (deckId is < 1 or > 2) throw new ArgumentOutOfRangeException(nameof(deckId), "DeckId must be 1 or 2.");

        return new Card
        {
            PlayerId = playerId,
            Rank = rank,
            Suit = suit,
            DeckId = deckId,
            Value = ToGameValue(rank)
        };
    }

    private static int ToGameValue(Rank rank) => rank switch
    {
        Rank.Jack => 11,
        Rank.Queen => 12,
        Rank.King => 13,
        Rank.Ace => 11,
        _ => (int)rank
    };
}