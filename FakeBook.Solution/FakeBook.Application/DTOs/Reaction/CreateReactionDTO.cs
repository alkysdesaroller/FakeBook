using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.Reaction;

public class CreateReactionDto
{
    public ReactionType Type { get; set; }
    public int PostId { get; set; }
    public string UserId { get; set; }
}