using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.ProfilePicture)
            .HasMaxLength(500);

        // Relaciones con FriendRequest
        builder.HasMany(u => u.SentRequests)
            .WithOne(fr => fr.Sender)
            .HasForeignKey(fr => fr.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.ReceivedRequests)
            .WithOne(fr => fr.Receiver)
            .HasForeignKey(fr => fr.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relaciones con BattleshipGame
        builder.HasMany(u => u.GamesAsPlayer1)
            .WithOne(g => g.Player1)
            .HasForeignKey(g => g.Player1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.GamesAsPlayer2)
            .WithOne(g => g.Player2)
            .HasForeignKey(g => g.Player2Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
