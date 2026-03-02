using System.Reflection;
using FakeBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.DbContext;

public class FakeBookDbContext  : Microsoft.EntityFrameworkCore.DbContext
{
    
    public FakeBookDbContext(DbContextOptions<FakeBookDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Reply> Replies { get; set; }
    public DbSet<Reaction> Reactions { get; set; }
    public DbSet<FriendShip> Friendships { get; set; }
    public DbSet<FriendRequest> FriendRequests { get; set; }
    public DbSet<BattleshipGame> BattleshipGames { get; set; }
    public DbSet<Ship> Ships { get; set; }
    public DbSet<ShipPosition> ShipPositions { get; set; }
    public DbSet<Attack> Attacks { get; set; }
    public DbSet<UserToken> UserTokens { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}