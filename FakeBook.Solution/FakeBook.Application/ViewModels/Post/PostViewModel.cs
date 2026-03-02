using FakeBook.Application.ViewModels.Comment;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.Post;

public class PostViewModel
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
    public List<CommentViewModel> Comments { get; set; }

    public bool IsOwner { get; set; }
    public ReactionType? CurrentUserReaction { get; set; }
}