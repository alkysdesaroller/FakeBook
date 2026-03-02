namespace FakeBook.Application.ViewModels.BattleShip;

public class GameStatsViewModel
{
    public int TotalGames { get; set; }
    public int GamesWon { get; set; }
    public int GamesLost { get; set; }
    public decimal WinRate { get; set; }
}