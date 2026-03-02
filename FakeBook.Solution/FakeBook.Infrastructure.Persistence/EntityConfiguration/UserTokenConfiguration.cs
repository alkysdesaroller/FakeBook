using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class UserTokenConfiguration  : IEntityTypeConfiguration<UserToken>
{
    public void Configure(EntityTypeBuilder<UserToken> builder)
    {
        
        builder.ToTable("UserTokens");

        builder.Property(ut => ut.Token)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(ut => ut.User)
            .WithMany()
            .HasForeignKey(ut => ut.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ut => ut.Token)
            .IsUnique();
    }
}