using FakeBook.Application.ViewModels.Reply;

namespace FakeBook.Application.ViewModels.Comment;

public class CommentViewModel
{
    public int Id { get; set; }
    public string Content { get; set; }  = string.Empty;
    public int PostId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserProfilePicture { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public List<ReplyViewModel>? Replies { get; set; } 

    public bool IsOwner { get; set; }

}