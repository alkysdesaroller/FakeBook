using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IFriendRequestRepository : IGenericRepository<FriendRequest>
{
    Task<List<FriendRequest>> GetPendingRequestsForUserAsync(string userId);
    Task<List<FriendRequest>> GetSentRequestsByUserAsync(string userId);
    Task<int> GetPendingRequestsCountAsync(string userId);
    Task<FriendRequest> GetRequestBetweenUsersAsync(string senderId, string receiverId);
    Task<bool> HasActiveFriendRequestAsync(string user1Id, string user2Id);
}