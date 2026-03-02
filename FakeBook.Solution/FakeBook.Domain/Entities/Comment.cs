using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class Comment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public int PostId { get; set; }
    public string UserId { get; set; } = string.Empty;
    
    //Navigate
    public Post? Post { get; set; }
    public User? User { get; set; }
    public ICollection<Reply>? Replies { get; set; }
}