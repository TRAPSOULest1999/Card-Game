using CardGame.Application.Abstractions;

namespace CardGame.Application.UseCases.Games.ListGames;

public sealed class ListGamesHandler
{
    private readonly IGameRepository _repo;

    public ListGamesHandler(IGameRepository repo) => _repo = repo;

    public async Task<PagedGamesResult> HandleAsync(ListGamesQuery query, CancellationToken ct)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 ? 10 : (query.PageSize > 100 ? 100 : query.PageSize);

        var (items, total) = await _repo.ListAsync(page, pageSize, ct);

        var summaries = items.Select(g => new GameSummary(g.Id, g.CreatedAt)).ToList();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        return new PagedGamesResult(summaries, page, pageSize, total, totalPages);
    }
}