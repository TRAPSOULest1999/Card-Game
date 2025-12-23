using CardGame.Domain.Entities;
using CardGame.Domain.Enums;

namespace CardGame.Domain.Services;

public sealed class ScoringService : IScoringService
{
    public IReadOnlyList<Score> ScoreHands(IReadOnlyDictionary<Guid, IReadOnlyList<Card>> hands)
    {
        var scores = hands.Select(kvp =>
        {
            var playerId = kvp.Key;
            var cards = kvp.Value;
            var sum = cards.Sum(c => c.Value);
            return Score.Create(playerId, sum);
        }).ToList();

        // Determine top by hand sum
        var maxSum = scores.Max(s => s.HandSum);
        var top = scores.Where(s => s.HandSum == maxSum).ToList();

        if (top.Count > 1)
        {
            // Apply tie-break ONLY to tied players (per assessment)
            foreach (var s in top)
            {
                var cards = hands[s.PlayerId];
                long product = 1;
                foreach (var card in cards)
                    product *= (int)card.Suit; // Suit mapping: Diamonds=1, Hearts=2, Spades=3, Clubs=4
                s.ApplySuitProduct(product);
            }
        }

        return scores;
    }

    public IReadOnlySet<Guid> DetermineWinners(IReadOnlyList<Score> scores)
    {
        var maxSum = scores.Max(s => s.HandSum);
        var top = scores.Where(s => s.HandSum == maxSum).ToList();

        if (top.Count == 1)
            return new HashSet<Guid> { top[0].PlayerId };

        var maxSuit = top.Max(s => s.SuitProduct ?? 0);
        var winners = top.Where(s => (s.SuitProduct ?? 0) == maxSuit).Select(s => s.PlayerId).ToHashSet();
        return winners;
    }
}