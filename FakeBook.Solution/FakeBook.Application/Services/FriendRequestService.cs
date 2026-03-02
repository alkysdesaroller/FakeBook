using AutoMapper;
using FakeBook.Application.DTOs.FriendShip;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.Services;

public class FriendRequestService(
    IFriendRequestRepository requestRepository,
    IFriendShipRepository friendshipRepository,
    IMapper mapper)
    : IFriendRequestService
{
    private readonly IFriendRequestRepository _requestRepository = requestRepository;
    private readonly IFriendShipRepository _friendshipRepository = friendshipRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<FriendRequestDto> SendFriendRequestAsync(CreateFriendRequestDto dto)
    {
        // Validar que no son amigos
        var areFriends = await _friendshipRepository.AreFriendsAsync(dto.SenderId, dto.ReceiverId);
        if (areFriends)
            return null;

        // Validar que no hay solicitud activa
        var hasActiveRequest = await _requestRepository.HasActiveFriendRequestAsync(dto.SenderId, dto.ReceiverId);
        if (hasActiveRequest)
            return null!;

        var request = _mapper.Map<FriendRequest>(dto);
        request = await _requestRepository.AddAsync(request);

        var requestDto = _mapper.Map<FriendRequestDto>(request);
        requestDto.MutualFriendsCount = await _friendshipRepository.GetMutualFriendsCountAsync(dto.SenderId, dto.ReceiverId);

        return requestDto;
    }

    public async Task<bool> AcceptFriendRequestAsync(int requestId, string userId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);
        if (request == null! || request.ReceiverId != userId || request.Status != FriendRequestStatus.Pending)
            return false;

        // Actualizar estado de solicitud
        request.Status = FriendRequestStatus.Accepted;
        await _requestRepository.UpdateAsync(request, requestId);

        // Crear amistad
        var friendship = new FriendShip
        {
            User1Id = request.SenderId,
            User2Id = request.ReceiverId,
            CreatedDate = DateTime.Now
        };

        await _friendshipRepository.AddAsync(friendship);

        return true;
    }

    public async Task<bool> RejectFriendRequestAsync(int requestId, string userId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);
        if (request == null! || request.ReceiverId != userId || request.Status != FriendRequestStatus.Pending)
            return false;

        request.Status = FriendRequestStatus.Rejected;
        await _requestRepository.UpdateAsync(request, requestId);

        return true;
    }

    public async Task<bool> DeleteFriendRequestAsync(int requestId, string userId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);
        if (request == null! || request.SenderId != userId)
            return false;

        await _requestRepository.DeleteAsync(request);
        return true;
    }

    public async Task<List<FriendRequestDto>> GetPendingRequestsAsync(string userId)
    {
        var requests = await _requestRepository.GetPendingRequestsForUserAsync(userId);
        var requestDtos = _mapper.Map<List<FriendRequestDto>>(requests);

        foreach (var dto in requestDtos)
        {
            dto.MutualFriendsCount = await _friendshipRepository.GetMutualFriendsCountAsync(dto.SenderId, dto.ReceiverId);
        }

        return requestDtos;
    }

    public async Task<List<FriendRequestDto>> GetSentRequestsAsync(string userId)
    {
        var requests = await _requestRepository.GetSentRequestsByUserAsync(userId);
        var requestDtos = _mapper.Map<List<FriendRequestDto>>(requests);

        foreach (var dto in requestDtos)
        {
            dto.MutualFriendsCount = await _friendshipRepository.GetMutualFriendsCountAsync(dto.SenderId, dto.ReceiverId);
        }

        return requestDtos;
    }

    public async Task<int> GetPendingRequestsCountAsync(string userId)
    {
        return await _requestRepository.GetPendingRequestsCountAsync(userId);
    }
}