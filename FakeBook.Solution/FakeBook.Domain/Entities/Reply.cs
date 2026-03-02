using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class Reply : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public int CommentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    
    //Navigate
    public Comment? Comment { get; set; }
    public User? User { get; set; }
}