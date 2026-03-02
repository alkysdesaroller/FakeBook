using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.Post;

public class UpdatePostDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public PostMediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}