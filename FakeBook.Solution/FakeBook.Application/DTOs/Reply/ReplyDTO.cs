namespace FakeBook.Application.DTOs.Reply;

public class ReplyDTO
{
    
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int CommentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserProfilePicture { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}