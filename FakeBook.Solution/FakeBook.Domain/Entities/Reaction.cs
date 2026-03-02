using FakeBook.Domain.Common;
using FakeBook.Domain.Enums;

namespace FakeBook.Domain.Entities;

public class Reaction : BaseEntity
{
    public int PostId { get; set; }
    public Post? Post { get; set; }

    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }

    public ReactionType Type { get; set; }
}