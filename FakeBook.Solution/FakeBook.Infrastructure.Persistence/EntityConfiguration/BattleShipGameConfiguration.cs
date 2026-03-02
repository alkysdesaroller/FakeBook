using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class BattleShipGameConfiguration : IEntityTypeConfiguration<BattleshipGame>
{
    public void Configure(EntityTypeBuilder<BattleshipGame> builder)
    {
        builder.ToTable("BattleshipGames");

        builder.HasOne(g => g.Winner)
            .WithMany()
            .HasForeignKey(g => g.WinnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Ships)
            .WithOne(s => s.Game)
            .HasForeignKey(s => s.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(g => g.Attacks)
            .WithOne(a => a.Game)
            .HasForeignKey(a => a.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índice para búsquedas de partidas activas
        builder.HasIndex(g => new { g.Status, g.Player1Id });
        builder.HasIndex(g => new { g.Status, g.Player2Id });
    }
}