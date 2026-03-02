namespace FakeBook.Application.ViewModels.BattleShip;

public class ShipSelectionViewModel
{
    public int GameId { get; set; }
    public List<ShipViewModel>? AvailableShips { get; set; } 
}