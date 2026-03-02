using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class ShipPostitionConfiguration : IEntityTypeConfiguration<ShipPosition>
{
    public void Configure(EntityTypeBuilder<ShipPosition> builder)
    {
        builder.ToTable("ShipPositions");

        // Índice para búsquedas rápidas por posición
        builder.HasIndex(sp => new { sp.ShipId, sp.Row, sp.Column });
    }
}