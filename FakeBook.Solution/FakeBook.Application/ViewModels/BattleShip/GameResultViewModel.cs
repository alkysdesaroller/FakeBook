namespace FakeBook.Application.ViewModels.BattleShip;

public class GameResultViewModel
{
    public int GameId { get; set; }
    public string Player1Username { get; set; } = string.Empty;
    public string Player2Username { get; set; } = string.Empty;
    public string WinnerUsername { get; set; } = string.Empty;
    public bool DidIWin { get; set; } 
    public DateTime CreatedDate { get; set; }
    public DateTime FinishedDate { get; set; }
    public TimeSpan GameDuration { get; set; }
    public AttackBoardViewModel? MyAttackBoard { get; set; }
    public AttackBoardViewModel? OpponentAttackBoard { get; set; }
    public MyBoardViewModel? MyShipBoard { get; set; }
}