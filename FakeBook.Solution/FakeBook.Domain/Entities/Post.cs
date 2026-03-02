using FakeBook.Domain.Common;
using FakeBook.Domain.Enums;

namespace FakeBook.Domain.Entities;

public class Post : BaseEntity
{

    public string Content { get; set; } = string.Empty;
    public PostMediaType MediaType { get; set; }
    public string? MediaUrl { get; set; }
    public string UserId { get; set; } = string.Empty;

    // Navegaciones
    public User? User { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<Reaction>? Reactions { get; set; }
}