using CardGame.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CardGame.Infrastructure.Persistence;

public sealed class CardGameDbContext : DbContext
{
    public CardGameDbContext(DbContextOptions<CardGameDbContext> options) : base(options) { }

    public DbSet<Game> Games => Set<Game>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Score> Scores => Set<Score>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(b =>
        {
            b.ToTable("games");
            b.HasKey(x => x.Id);
            b.Property(x => x.CreatedAt).IsRequired();
            b.Property(x => x.Status).IsRequired();
            b.HasMany(x => x.Players).WithOne().HasForeignKey(p => p.GameId);
        });

        modelBuilder.Entity<Player>(b =>
        {
            b.ToTable("players");
            b.HasKey(x => x.Id);
            b.Property(x => x.Seat).IsRequired();
            b.Property(x => x.Name).IsRequired();
            b.HasMany(x => x.Cards).WithOne().HasForeignKey(c => c.PlayerId);
            b.OwnsOne(x => x.Score, sb =>
            {
                sb.ToTable("scores");
                sb.WithOwner().HasForeignKey("PlayerId");
                sb.Property<Guid>("PlayerId");
                sb.HasKey("PlayerId");
                sb.Property(x => x.HandSum).IsRequired();
                sb.Property(x => x.SuitProduct);
                sb.Property(x => x.TieBreakerApplied).IsRequired();
                sb.Property(x => x.IsWinner).IsRequired();
            });
        });

        modelBuilder.Entity<Card>(b =>
        {
            b.ToTable("cards");
            b.HasKey(x => x.Id);
            b.Property(x => x.DeckId).IsRequired();
            b.Property(x => x.Value).IsRequired();
            b.Property(x => x.Rank).IsRequired();
            b.Property(x => x.Suit).IsRequired();
        });
    }
}