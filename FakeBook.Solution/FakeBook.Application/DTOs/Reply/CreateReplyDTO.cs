namespace FakeBook.Application.DTOs.Reply;

public class CreateReplyDTO
{
    public string Content { get; set; } = string.Empty;
    public int CommentId { get; set; }
    public string UserId { get; set; } = string.Empty;
}