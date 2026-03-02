using FakeBook.Application.DTOs.FriendShip;

namespace FakeBook.Application.Interfaces.Services;

public interface IFriendshipService
{
    
    Task<List<FriendDto>> GetUserFriendsAsync(string userId);
    Task<bool> RemoveFriendshipAsync(string userId, string friendId);
    Task<bool> AreFriendsAsync(string user1Id, string user2Id);
    Task<int> GetMutualFriendsCountAsync(string user1Id, string user2Id);
}