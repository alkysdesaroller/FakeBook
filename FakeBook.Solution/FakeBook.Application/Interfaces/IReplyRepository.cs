using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IReplyRepository :  IGenericRepository<Reply>
{
    Task<List<Reply>> GetRepliesByCommentIdAsync(int commentId);
}