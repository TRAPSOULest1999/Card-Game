using CardGame.Application.Abstractions;
using CardGame.Domain.Entities;
using CardGame.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardGame.Infrastructure.Repositories;

public sealed class GameRepository : IGameRepository
{
    private readonly CardGameDbContext _db;

    public GameRepository(CardGameDbContext db) => _db = db;

    public async Task AddAsync(Game game, CancellationToken ct)
    {
        _db.Games.Add(game);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<Game?> GetByIdAsync(Guid gameId, CancellationToken ct)
    {
        return await _db.Games
            .Include(g => g.Players)
                .ThenInclude(p => p.Cards)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == gameId, ct);
    }

    public async Task<(IReadOnlyList<Game> Items, int TotalItems)> ListAsync(int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Games.AsNoTracking();

        var total = await query.CountAsync(ct);
        // SQLite cannot ORDER BY DateTimeOffset server-side; paginate in memory.
        var items = query
            .AsEnumerable()
            .OrderByDescending(g => g.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (items, total);
    }
}
