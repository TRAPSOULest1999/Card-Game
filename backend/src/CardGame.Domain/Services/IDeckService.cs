using CardGame.Domain.Entities;

namespace CardGame.Domain.Services;

public interface IDeckService
{
    IReadOnlyList<(int DeckId, CardPrototype Card)> BuildTwoDecks();
    IReadOnlyList<(int DeckId, CardPrototype Card)> Shuffle(IReadOnlyList<(int DeckId, CardPrototype Card)> deck);
    Dictionary<Guid, List<(int DeckId, CardPrototype Card)>> Deal(
        IReadOnlyList<Guid> playerIds,
        IReadOnlyList<(int DeckId, CardPrototype Card)> deck);
}
