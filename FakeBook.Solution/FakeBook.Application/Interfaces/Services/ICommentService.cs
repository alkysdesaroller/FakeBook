using FakeBook.Application.DTOs.Comment;

namespace FakeBook.Application.Interfaces.Services;

public interface ICommentService
{
    Task<CommentDto> CreateCommentAsync(CreateCommentDto dto);
    Task<bool> UpdateCommentAsync(UpdateCommentDto dto);
    Task<bool> DeleteCommentAsync(int commentId, string userId);
    Task<List<CommentDto>> GetCommentsByPostIdAsync(int postId);
}