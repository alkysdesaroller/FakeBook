using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class ReplyRepository(FakeBookDbContext context) : GenericRepository<Reply>(context), IReplyRepository
{
    public async Task<List<Reply>> GetRepliesByCommentIdAsync(int commentId)
    {
        return await _entities
            .Include(r => r.User)
            .Where(r => r.CommentId == commentId)
            .OrderBy(r => r.CreatedDate)
            .ToListAsync();
    }
}