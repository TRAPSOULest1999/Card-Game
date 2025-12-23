using CardGame.Api.Contracts.Games;
using CardGame.Domain.Entities;

namespace CardGame.Api.Mapping;

public static class GameMappings
{
    public static GameResultResponse ToResponse(this Game game)
    {
        var players = game.Players
            .OrderBy(p => p.Seat)
            .Select(p =>
            {
                var score = p.Score;

                return new PlayerResultResponse(
                    PlayerId: p.Id,
                    Seat: p.Seat,
                    Name: p.Name,
                    Cards: p.Cards.Select(c => new CardResponse(
                        Rank: c.Rank.ToString(),
                        Suit: c.Suit.ToString(),
                        Value: c.Value,
                        DeckId: c.DeckId
                    )).ToList(),
                    HandSum: score?.HandSum ?? 0,
                    SuitProduct: score?.SuitProduct,
                    TieBreakerApplied: score?.TieBreakerApplied ?? false,
                    IsWinner: score?.IsWinner ?? false
                );
            })
            .ToList();

        var winnerIds = players.Where(x => x.IsWinner).Select(x => x.PlayerId).ToList();
        var tieBreakOccurred = players.Any(x => x.TieBreakerApplied);

        return new GameResultResponse(
            GameId: game.Id,
            CreatedAt: game.CreatedAt,
            Players: players,
            WinnerPlayerIds: winnerIds,
            TieBreakOccurred: tieBreakOccurred
        );
    }
}
