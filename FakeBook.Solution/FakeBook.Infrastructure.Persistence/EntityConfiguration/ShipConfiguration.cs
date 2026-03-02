using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class ShipConfiguration :  IEntityTypeConfiguration<Ship>
{
    public void Configure(EntityTypeBuilder<Ship> builder)
    {
        builder.ToTable("Ships");

        builder.HasOne(s => s.Owner)
            .WithMany(u => u.Ships)
            .HasForeignKey(s => s.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Positions)
            .WithOne(sp => sp.Ship)
            .HasForeignKey(sp => sp.ShipId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}