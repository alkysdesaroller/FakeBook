using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FakeBook.Infrastructure.Persistence.EntityConfiguration;

public class ReplyConfiguration : IEntityTypeConfiguration<Reply>
{
    public void Configure(EntityTypeBuilder<Reply> builder)
    {
        builder.ToTable("Replies");

        builder.Property(r => r.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasOne(r => r.User)
            .WithMany(u => u.Replies)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}