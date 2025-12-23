using CardGame.Domain.Entities;

namespace CardGame.Application.Abstractions;

public interface IGameRepository
{
    Task AddAsync(Game game, CancellationToken ct);
    Task<Game?> GetByIdAsync(Guid gameId, CancellationToken ct);
    Task<(IReadOnlyList<Game> Items, int TotalItems)> ListAsync(int page, int pageSize, CancellationToken ct);
}