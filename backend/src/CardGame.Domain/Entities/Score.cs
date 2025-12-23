namespace CardGame.Domain.Entities;

public sealed class Score
{
    public Guid PlayerId { get; private set; }
    public int HandSum { get; private set; }
    public long? SuitProduct { get; private set; }
    public bool TieBreakerApplied { get; private set; }
    public bool IsWinner { get; private set; }

    private Score() { }

    public static Score Create(Guid playerId, int handSum) =>
        new() { PlayerId = playerId, HandSum = handSum };

    public void ApplySuitProduct(long suitProduct)
    {
        SuitProduct = suitProduct;
        TieBreakerApplied = true;
    }

    public void MarkWinner() => IsWinner = true;
}
