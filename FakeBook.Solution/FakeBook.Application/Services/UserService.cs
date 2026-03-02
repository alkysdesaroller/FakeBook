using AutoMapper;
using FakeBook.Application.DTOs.User;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;

namespace FakeBook.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IFriendShipRepository friendshipRepository,
    IFriendRequestRepository friendRequestRepository,
    IBattleshipGameRepository gameRepository,
    IMapper mapper)
    : IUserService
{
    private readonly IFriendShipRepository _friendshipRepository = friendshipRepository;
    private readonly IFriendRequestRepository _friendRequestRepository = friendRequestRepository;
    private readonly IBattleshipGameRepository _gameRepository = gameRepository;

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await userRepository.GetByIdAsync(id);
        return mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> GetByUsernameAsync(string username)
    {
        var user = await userRepository.GetByUsernameAsync(username);
        return mapper.Map<UserDto>(user);
    }

    public async Task<List<UserDto>> GetAllActiveUsersAsync()
    {
        var users = await userRepository.GetAllActiveUsersAsync();
        return mapper.Map<List<UserDto>>(users);
    }

    public async Task<bool> UpdateProfileAsync(UpdateUserDTO dto)
    {
        var user = await userRepository.GetByIdAsync(dto.Id);
        if (user == null!)
            return false;

        user.Name = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;

        if (!string.IsNullOrEmpty(dto.ProfilePicture))
        {
            user.ProfilePicture = dto.ProfilePicture;
        }

        // Actualizar contraseña si se proporcionó
        if (!string.IsNullOrEmpty(dto.Password))
        {
            // Esto se debe manejar con UserManager en el controlador
            // Aquí solo actualizamos los otros campos
        }

        return true;
    }

    public async Task<List<UserDto>> GetAvailableUsersForFriendRequestAsync(string currentUserId)
    {
        var allUsers = await userRepository.GetAllActiveUsersAsync();
        var friends = await _friendshipRepository.GetUserFriendsAsync(currentUserId);
        var friendIds = friends.Select(f => f.Id).ToList();

        // Filtrar usuarios
        var availableUsers = allUsers.Where(u => 
                u.Id != currentUserId && // No yo mismo
                !friendIds.Contains(u.Id) // No mis amigos
        ).ToList();

        // Filtrar usuarios con solicitudes activas
        var filtered = new List<UserDto>();
        foreach (var user in availableUsers)
        {
            var hasActiveRequest = await _friendRequestRepository.HasActiveFriendRequestAsync(currentUserId, user.Id);
            if (!hasActiveRequest)
            {
                var userDto = mapper.Map<UserDto>(user);
                userDto.MutualFriendsCount = await _friendshipRepository.GetMutualFriendsCountAsync(currentUserId, user.Id);
                filtered.Add(userDto);
            }
        }

        return filtered;
    }

    public async Task<List<UserDto>> GetAvailableUsersForBattleshipAsync(string currentUserId)
    {
        var friends = await _friendshipRepository.GetUserFriendsAsync(currentUserId);
        var availableFriends = new List<UserDto>();

        foreach (var friend in friends)
        {
            var hasActiveGame = await _gameRepository.HasActiveGameBetweenUsersAsync(currentUserId, friend.Id);
            if (!hasActiveGame)
            {
                availableFriends.Add(mapper.Map<UserDto>(friend));
            }
        }

        return availableFriends;
    }
}