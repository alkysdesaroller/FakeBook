using FakeBook.Application.DTOs.FriendShip;

namespace FakeBook.Application.Interfaces.Services;

public interface IFriendRequestService
{
    
    Task<FriendRequestDto> SendFriendRequestAsync(CreateFriendRequestDto dto);
    Task<bool> AcceptFriendRequestAsync(int requestId, string userId);
    Task<bool> RejectFriendRequestAsync(int requestId, string userId);
    Task<bool> DeleteFriendRequestAsync(int requestId, string userId);
    Task<List<FriendRequestDto>> GetPendingRequestsAsync(string userId);
    Task<List<FriendRequestDto>> GetSentRequestsAsync(string userId);
    Task<int> GetPendingRequestsCountAsync(string userId);
}