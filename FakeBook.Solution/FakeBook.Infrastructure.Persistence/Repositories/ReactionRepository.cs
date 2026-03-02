using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class ReactionRepository(FakeBookDbContext context) :  GenericRepository<Reaction>(context), IReactionRepository
{
    public async Task<Reaction> GetUserReactionOnPostAsync(string userId, int postId)
    {
        return (await _entities
            .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId))!;
    }

    public async Task<int> GetPostLikesCountAsync(int postId)
    {
        return await _entities
            .CountAsync(r => r.PostId == postId && r.Type == ReactionType.Like);
    }

    public async Task<int> GetPostDislikesCountAsync(int postId)
    {
        return await _entities
            .CountAsync(r => r.PostId == postId && r.Type == ReactionType.Dislike);
    }
}