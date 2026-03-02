using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class GameListViewModel
{
    public int Id { get; set; }
    public string OpponentId { get; set; } = string.Empty;
    public string OpponentUsername { get; set; } = string.Empty;
    public string OpponentFullName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public TimeSpan GameDuration { get; set; }
    public GameStatus Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public bool IsMyTurn { get; set; }
    public string WinnerId { get; set; } = string.Empty;
    public bool IsWinner { get; set; }
}