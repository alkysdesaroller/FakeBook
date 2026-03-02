using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip;

public class BattleshipGameDto
{
    public int Id { get; set; }
    public string Player1Id { get; set; } = string.Empty;
    public string Player1Username { get; set; } = string.Empty;
    public string Player1FullName { get; set; } = string.Empty;
    public string Player2Id { get; set; } = string.Empty;
    public string Player2Username { get; set; } = string.Empty;
    public string Player2FullName { get; set; } = string.Empty;
    public GameStatus Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string WinnerId { get; set; } = string.Empty;
    public string WinnerUsername { get; set; } = string.Empty;
    public string CurrentTurnUserId { get; set; } = string.Empty;
    public string CurrentTurnUsername { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? FinishedDate { get; set; }
    public DateTime LastActivityDate { get; set; }
    public bool Player1Ready { get; set; }
    public bool Player2Ready { get; set; }
    public TimeSpan GameDuration { get; set; }
    public bool IsWinner { get; set; }
    public bool IsMyTurn { get; set; }
}