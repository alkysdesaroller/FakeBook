using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface ICommentRespository : IGenericRepository<Comment>
{
    Task<List<Comment>> GetCommentsByPostIdAsync(int postId);
    Task<Comment> GetCommentWithRepliesAsync(int commentId);
}