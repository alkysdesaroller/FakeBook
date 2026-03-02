using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class AttackConfiguration : IEntityTypeConfiguration<Attack>
{
    public void Configure(EntityTypeBuilder<Attack> builder)
    {
        builder.ToTable("Attacks");

        builder.HasOne(a => a.Attacker)
            .WithMany(u => u.Attacks)
            .HasForeignKey(a => a.AttackerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.HitShip)
            .WithMany()
            .HasForeignKey(a => a.HitShipId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice para búsquedas
        builder.HasIndex(a => new { a.GameId, a.Row, a.Column });
    }
}