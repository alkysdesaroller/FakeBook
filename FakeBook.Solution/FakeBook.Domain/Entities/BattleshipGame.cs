using FakeBook.Domain.Common;
using FakeBook.Domain.Enums;

namespace FakeBook.Domain.Entities;

public class BattleshipGame : BaseEntity
{
    public string Player1Id { get; set; } = string.Empty;
    public string Player2Id { get; set; } = string.Empty;
    public GameStatus Status { get; set; } 
    public string? WinnerId { get; set; }
    public string? CurrentTurnUserId { get; set; }
    public DateTime? FinishedDate { get; set; }
    public DateTime LastActivityDate { get; set; }
    public bool Player1Ready { get; set; }
    public bool Player2Ready { get; set; }

    // Navegación
    public User? Player1 { get; set; }
    public User? Player2 { get; set; }
    public User? Winner { get; set; }
    public ICollection<Ship>? Ships { get; set; }
    public ICollection<Attack>? Attacks { get; set; }
}