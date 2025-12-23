using CardGame.Domain.Entities;

namespace CardGame.Domain.Services;

public interface IScoringService
{
    IReadOnlyList<Score> ScoreHands(IReadOnlyDictionary<Guid, IReadOnlyList<Card>> hands);
    IReadOnlySet<Guid> DetermineWinners(IReadOnlyList<Score> scores);
}