using FakeBook.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace FakeBook.Domain.Entities;

public class User : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    
    //Navigate
    public ICollection<Post>? Posts { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<Reply>? Replies { get; set; }
    public IEnumerable<Reaction>? Reactions { get; set; }
    
    // Friendship Request 
    public ICollection<FriendRequest>? SentRequests { get; set; }
    public ICollection<FriendRequest>? ReceivedRequests { get; set; }
    
    //Battleship
    public ICollection<BattleshipGame>? GamesAsPlayer1 { get; set; }
    public ICollection<BattleshipGame>? GamesAsPlayer2 { get; set; }
    public ICollection<Ship>? Ships { get; set; }
    public ICollection<Attack>? Attacks { get; set; }
}

