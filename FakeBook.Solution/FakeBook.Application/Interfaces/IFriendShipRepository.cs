using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IFriendShipRepository :  IGenericRepository<FriendShip>
{
    Task<List<User>> GetUserFriendsAsync(string userId);
    Task<bool> AreFriendsAsync(string user1Id, string user2Id);
    Task<FriendShip?> GetFriendshipAsync(string user1Id, string user2Id);
    Task<int> GetMutualFriendsCountAsync(string user1Id, string user2Id);
} 