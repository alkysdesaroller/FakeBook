using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class CommentRepository(FakeBookDbContext context) : GenericRepository<Comment>(context), ICommentRespository
{
    public async Task<List<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        return await _entities
            .Include(c => c.User)
            .Include(c => c.Replies)
                .ThenInclude(r => r.User)
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.PostId)
            .ToListAsync();
    }

    public async Task<Comment> GetCommentWithRepliesAsync(int commentId)
    {
      return (await _entities
          .Include(c => c.User)
          .Include(c => c.Replies)
          .ThenInclude(r => r.User)
          .FirstOrDefaultAsync(c => c.Id == commentId))!;
    }
}