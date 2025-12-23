using CardGame.Application.Abstractions;
using CardGame.Domain.Entities;
using CardGame.Domain.Services;

namespace CardGame.Application.UseCases.Games.CreateGame;

public sealed class CreateGameHandler
{
    private readonly IDeckService _deckService;
    private readonly IScoringService _scoringService;
    private readonly IGameRepository _repo;

    public CreateGameHandler(IDeckService deckService, IScoringService scoringService, IGameRepository repo)
    {
        _deckService = deckService;
        _scoringService = scoringService;
        _repo = repo;
    }

    public async Task<CreateGameResult> HandleAsync(CreateGameCommand cmd, CancellationToken ct)
    {
        // Validate optional names
        if (cmd.PlayerNames is { Count: > 0 } && cmd.PlayerNames.Count != 6)
            throw new ArgumentException("playerNames must contain exactly 6 names if provided.");

        var game = Game.CreateWithSixPlayers(cmd.PlayerNames);

        // Build -> Shuffle -> Deal
        var deck = _deckService.BuildTwoDecks();
        var shuffled = _deckService.Shuffle(deck);
        var playerIds = game.Players.Select(p => p.Id).ToList();
        var dealt = _deckService.Deal(playerIds, shuffled);

        // Attach cards to players
        var hands = new Dictionary<Guid, IReadOnlyList<Card>>(6);
        foreach (var player in game.Players)
        {
            var prototypes = dealt[player.Id];
            var cards = prototypes
                .Select(x => Card.Create(player.Id, x.Card.Rank, x.Card.Suit, x.DeckId))
                .ToList();

            player.SetCards(cards);
            hands[player.Id] = cards;
        }

        // Score + winners
        var scores = _scoringService.ScoreHands(hands);
        var winners = _scoringService.DetermineWinners(scores);

        foreach (var player in game.Players)
        {
            var score = scores.Single(s => s.PlayerId == player.Id);
            if (winners.Contains(player.Id))
                score.MarkWinner();

            player.SetScore(score);
        }

        game.Complete();

        await _repo.AddAsync(game, ct);

        return new CreateGameResult(game);
    }
}