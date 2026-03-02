using AutoMapper;
using FakeBook.Application.DTOs.FriendShip;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;

namespace FakeBook.Application.Services;

public class FriendshipService(IFriendShipRepository friendshipRepository, IMapper mapper) : IFriendshipService
{
    private readonly IFriendShipRepository _friendshipRepository = friendshipRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<List<FriendDto>> GetUserFriendsAsync(string userId)
    {
        var friends = await _friendshipRepository.GetUserFriendsAsync(userId);
        return _mapper.Map <List<FriendDto>>(friends); 
    }

    public async Task<bool> RemoveFriendshipAsync(string userId, string friendId)
    {
        var friendship = await _friendshipRepository.GetFriendshipAsync(userId, friendId);
        if (friendship == null)
            return false;

        await _friendshipRepository.DeleteAsync(friendship);
        return true;
    }

    public async Task<bool> AreFriendsAsync(string user1Id, string user2Id)
    {
        return await _friendshipRepository.AreFriendsAsync(user1Id, user2Id);
    }

    public async Task<int> GetMutualFriendsCountAsync(string user1Id, string user2Id)
    {
        return await _friendshipRepository.GetMutualFriendsCountAsync(user1Id, user2Id);
    }
}