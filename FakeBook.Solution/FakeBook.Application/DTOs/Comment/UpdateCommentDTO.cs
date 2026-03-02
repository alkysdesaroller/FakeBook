namespace FakeBook.Application.DTOs.Comment;

public class UpdateCommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } =  string.Empty;
    public string UserId { get; set; } =  string.Empty;
}