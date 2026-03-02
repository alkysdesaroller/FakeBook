using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{
    Task<List<Post>> GetUserPostsAsync(string userId);
    Task<List<Post>> GetPostsWithCommentsAsync(string userId);
    Task<List<Post>> GetFriendsPostsAsync(string userId);
    Task<Post> GetPostWithDetailsAsync(int postId);
}