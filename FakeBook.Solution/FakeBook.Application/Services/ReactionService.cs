using AutoMapper;
using FakeBook.Application.DTOs.Reaction;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;

namespace FakeBook.Application.Services;

public class ReactionService(IReactionRepository reactionRepository, IMapper mapper) : IReactionService
{
    private readonly IReactionRepository _reactionRepository = reactionRepository;
    private readonly IMapper _mapper = mapper;
    
    public async Task<ReactionDto> AddOrUpdateReactionAsync(CreateReactionDto dto)
    {
        var existingReaction = await _reactionRepository.GetUserReactionOnPostAsync(dto.UserId,  dto.PostId);
        if (existingReaction == null!)
        {
            existingReaction!.Type = dto.Type;
            await reactionRepository.UpdateAsync(existingReaction, existingReaction.Id);
            return _mapper.Map<ReactionDto>(existingReaction);
        }
        else
        {
            var reaction = _mapper.Map<Reaction>(existingReaction);
            reaction = await _reactionRepository.AddAsync(reaction);
            return _mapper.Map<ReactionDto>(reaction);
        }
    }

    public async Task<bool> RemoveReactionAsync(int postId, string userId)
    {
        var reaction = await _reactionRepository.GetUserReactionOnPostAsync(userId, postId);
        if (reaction == null!)
            return false;

        await _reactionRepository.DeleteAsync(reaction);
        return true;
    }

    public async Task<ReactionDto> GetUserReactionOnPostAsync(string userId, int postId)
    {
        var reaction = await _reactionRepository.GetUserReactionOnPostAsync(userId, postId);
        return _mapper.Map<ReactionDto>(reaction);
    }

    public async Task<ReactionStatsDTO> GetPostReactionStatsAsync(int postId)
    {
        var stats = new ReactionStatsDTO
        {
            LikesCount = await _reactionRepository.GetPostLikesCountAsync(postId),
            DislikesCount = await _reactionRepository.GetPostDislikesCountAsync(postId)
        };

        return stats;
    }
}