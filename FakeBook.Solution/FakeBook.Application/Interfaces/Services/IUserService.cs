using FakeBook.Application.DTOs.User;

namespace FakeBook.Application.Interfaces.Services;

public interface IUserService 
{
    Task<UserDto> GetByIdAsync(string id);
    Task<UserDto> GetByUsernameAsync(string username);
    Task<List<UserDto>> GetAllActiveUsersAsync();
    Task<bool> UpdateProfileAsync(UpdateUserDTO dto);
    Task<List<UserDto>> GetAvailableUsersForFriendRequestAsync(string currentUserId);
    Task<List<UserDto>> GetAvailableUsersForBattleshipAsync(string currentUserId);
}
