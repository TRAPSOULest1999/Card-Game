namespace CardGame.Domain.Entities;

public sealed class Player
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid GameId { get; private set; }
    public int Seat { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public List<Card> Cards { get; private set; } = new();
    public Score? Score { get; private set; }

    private Player() { }

    public static Player Create(Guid gameId, int seat, string name)
    {
        if (seat is < 1 or > 6) throw new ArgumentOutOfRangeException(nameof(seat), "Seat must be 1..6.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));

        return new Player
        {
            GameId = gameId,
            Seat = seat,
            Name = name.Trim()
        };
    }

    public void SetCards(IEnumerable<Card> cards)
    {
        var list = cards.ToList();
        if (list.Count != 5) throw new ArgumentException("A player must have exactly 5 cards.");
        Cards = list;
    }

    public void SetScore(Score score) => Score = score;
}
