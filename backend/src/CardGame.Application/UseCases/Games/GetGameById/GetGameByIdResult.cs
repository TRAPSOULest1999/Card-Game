using CardGame.Domain.Entities;

namespace CardGame.Application.UseCases.Games.GetGameById;

public sealed class GetGameByIdResult
{
    public Game Game { get; }

    public GetGameByIdResult(Game game) => Game = game;
}
