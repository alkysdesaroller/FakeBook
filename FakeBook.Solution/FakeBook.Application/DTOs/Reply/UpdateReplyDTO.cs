namespace FakeBook.Application.DTOs.Reply;

public class UpdateReplyDTO
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}