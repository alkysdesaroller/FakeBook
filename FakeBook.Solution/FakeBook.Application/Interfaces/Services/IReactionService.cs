using FakeBook.Application.DTOs.Reaction;

namespace FakeBook.Application.Interfaces.Services;

public interface IReactionService
{
    Task<ReactionDto> AddOrUpdateReactionAsync(CreateReactionDto dto);
    Task<bool> RemoveReactionAsync(int postId, string userId);
    Task<ReactionDto> GetUserReactionOnPostAsync(string userId, int postId);
    Task<ReactionStatsDTO> GetPostReactionStatsAsync(int postId);
}