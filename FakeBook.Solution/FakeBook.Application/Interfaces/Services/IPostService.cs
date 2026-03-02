using FakeBook.Application.DTOs.Post;

namespace FakeBook.Application.Interfaces.Services;

public interface IPostService
{
    
    Task<PostDto> CreatePostAsync(CreatePostDto dto);
    Task<bool> UpdatePostAsync(UpdatePostDto dto);
    Task<bool> DeletePostAsync(int postId, string userId);
    Task<PostDto> GetPostByIdAsync(int postId);
    Task<List<PostDto>> GetUserPostsAsync(string userId);
    Task<List<PostDto>> GetFriendsPostsAsync(string userId);
    Task<List<PostDto>> GetFriendPostsAsync(string currentUserId, string friendId);
}