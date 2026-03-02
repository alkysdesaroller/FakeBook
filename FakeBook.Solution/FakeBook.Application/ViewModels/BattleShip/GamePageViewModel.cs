namespace FakeBook.Application.ViewModels.BattleShip;

public class GamePageViewModel
{
    public List<GameListViewModel>? ActiveGames { get; set; }
    public List<GameListViewModel>? FinishedGames { get; set; }
    public GameStatsViewModel Stats { get; set; }
}