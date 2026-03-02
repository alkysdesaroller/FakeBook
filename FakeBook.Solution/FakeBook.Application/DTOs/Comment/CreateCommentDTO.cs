namespace FakeBook.Application.DTOs.Comment;

public class CreateCommentDto
{
    public string Content { get; set; } =  string.Empty;
    public int PostId { get; set; }
    public string UserId { get; set; } = string.Empty;
}