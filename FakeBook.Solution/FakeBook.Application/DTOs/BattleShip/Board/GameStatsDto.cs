namespace FakeBook.Application.DTOs.BattleShip.Board;

public class GameStatsDto
{
    public int TotalGames { get; set; }
    public int GamesWon { get; set; }
    public int GamesLost { get; set; }
    public decimal WinRate { get; set; }
}