using CardGame.Domain.Entities;
using CardGame.Domain.Enums;
using CardGame.Domain.Exceptions;

namespace CardGame.Domain.Services;

public sealed class DeckService : IDeckService
{
    private static readonly Rank[] Ranks =
        [Rank.Two, Rank.Three, Rank.Four, Rank.Five, Rank.Six, Rank.Seven, Rank.Eight, Rank.Nine, Rank.Ten, Rank.Jack, Rank.Queen, Rank.King, Rank.Ace];

    private static readonly Suit[] Suits = [Suit.Diamonds, Suit.Hearts, Suit.Spades, Suit.Clubs];

    private readonly Random _rng;

    public DeckService() : this(new Random()) { }
    public DeckService(Random rng) => _rng = rng;

    public IReadOnlyList<(int DeckId, CardPrototype Card)> BuildTwoDecks()
    {
        var list = new List<(int, CardPrototype)>(104);

        for (int deckId = 1; deckId <= 2; deckId++)
        {
            foreach (var suit in Suits)
            foreach (var rank in Ranks)
                list.Add((deckId, new CardPrototype(rank, suit)));
        }

        return list;
    }

    public IReadOnlyList<(int DeckId, CardPrototype Card)> Shuffle(IReadOnlyList<(int DeckId, CardPrototype Card)> deck)
    {
        var list = deck.ToList();
        for (int i = list.Count - 1; i > 0; i--)
        {
            var j = _rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }

    public Dictionary<Guid, List<(int DeckId, CardPrototype Card)>> Deal(IReadOnlyList<Guid> playerIds, IReadOnlyList<(int DeckId, CardPrototype Card)> deck)
    {
        if (playerIds.Count != 6)
            throw new InvalidDeckStateException("Exactly 6 players are required.");

        const int cardsEach = 5;
        var required = playerIds.Count * cardsEach;
        if (deck.Count < required)
            throw new InvalidDeckStateException("Not enough cards to deal hands.");

        var result = playerIds.ToDictionary(id => id, _ => new List<(int, CardPrototype)>(cardsEach));

        int index = 0;
        // Deal round-robin
        for (int c = 0; c < cardsEach; c++)
        {
            foreach (var pid in playerIds)
            {
                result[pid].Add(deck[index]);
                index++;
            }
        }

        return result;
    }
}
