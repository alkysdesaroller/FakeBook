using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IReactionRepository : IGenericRepository<Reaction>
{
    Task<Reaction> GetUserReactionOnPostAsync(string userId, int postId);
    Task<int> GetPostLikesCountAsync(int postId);
    Task<int> GetPostDislikesCountAsync(int postId);
}