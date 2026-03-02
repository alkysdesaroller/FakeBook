using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class FriendshipRepository(FakeBookDbContext context) : GenericRepository<FriendShip>(context), IFriendShipRepository
{
    public async Task<List<User>> GetUserFriendsAsync(string userId)
    {
        var friendships = await _entities
            .Include(f => f.User1)
            .Include(f => f.User2)
            .Where(f => f.User1!.Id == userId && f.User2!.Id == userId)
            .ToListAsync();
        
        var friends = new List<User>();
        foreach (var friendship in friendships)
        {
            friends.Add((friendship.User1 ==  friendship.User2 ? friendship.User1 : friendship.User2)!);
        }
        return friends;
    }

    public async Task<bool> AreFriendsAsync(string user1Id, string user2Id)
    {
        return await _entities.AnyAsync(f => 
            (f.User1Id == user1Id && f.User2Id == user2Id) ||
            (f.User1Id == user2Id && f.User2Id == user1Id));
    }

    public async Task<FriendShip?> GetFriendshipAsync(string user1Id, string user2Id)
    {
        return await _entities.FirstOrDefaultAsync(f =>
            (f.User1Id == user1Id && f.User2Id == user2Id) ||
            (f.User1Id == user2Id && f.User2Id == user1Id));
    }

    public async Task<int> GetMutualFriendsCountAsync(string user1Id, string user2Id)
    {
        var user1Friends = await _entities
            .Where(f => f.User1Id == user1Id || f.User2Id == user1Id)
            .Select(f => f.User1Id == user1Id ? f.User2Id : f.User1Id)
            .ToListAsync();

        var user2Friends = await _entities
            .Where(f => f.User1Id == user2Id || f.User2Id == user2Id)
            .Select(f => f.User1Id == user2Id ? f.User2Id : f.User1Id)
            .ToListAsync();

        return user1Friends.Intersect(user2Friends).Count();
    }
}