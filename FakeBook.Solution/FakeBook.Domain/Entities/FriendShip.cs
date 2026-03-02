using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class FriendShip : BaseEntity
{
    public string User1Id { get; set; } = string.Empty;
    public string User2Id { get; set; } = string.Empty;
    
    //Navigete AGAINNNN!!!!!
    public User? User1 { get; set; }
    public User? User2 { get; set; }
}