using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class FriendRequestConfiguration : IEntityTypeConfiguration<FriendRequest>
{
    public void Configure(EntityTypeBuilder<FriendRequest> builder)
    {
        
        builder.ToTable("FriendRequests");

        // Índice para búsquedas rápidas
        builder.HasIndex(fr => new { fr.SenderId, fr.ReceiverId, fr.Status });
    }
}