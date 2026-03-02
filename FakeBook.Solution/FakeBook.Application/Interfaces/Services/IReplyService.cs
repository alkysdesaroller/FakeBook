using FakeBook.Application.DTOs.Reply;

namespace FakeBook.Application.Interfaces.Services;

public interface IReplyService
{
    Task<ReplyDTO> CreateReplyAsync(CreateReplyDTO dto);
    Task<bool> UpdateReplyAsync(UpdateReplyDTO dto);
    Task<bool> DeleteReplyAsync(int replyId, string userId);
    Task<List<ReplyDTO>> GetRepliesByCommentIdAsync(int commentId);
}