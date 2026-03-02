using FakeBook.Application.DTOs.Comment;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.Post;

public class PostDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public PostMediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserProfilePicture { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }
    public List<CommentDto>? Comments { get; set; }
}