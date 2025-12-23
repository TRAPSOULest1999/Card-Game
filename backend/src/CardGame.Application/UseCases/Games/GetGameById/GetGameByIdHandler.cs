using CardGame.Application.Abstractions;

namespace CardGame.Application.UseCases.Games.GetGameById;

public sealed class GetGameByIdHandler
{
    private readonly IGameRepository _repo;

    public GetGameByIdHandler(IGameRepository repo) => _repo = repo;

    public async Task<GetGameByIdResult?> HandleAsync(GetGameByIdQuery query, CancellationToken ct)
    {
        var game = await _repo.GetByIdAsync(query.GameId, ct);
        return game is null ? null : new GetGameByIdResult(game);
    }
}