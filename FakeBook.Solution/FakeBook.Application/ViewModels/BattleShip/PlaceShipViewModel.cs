using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class PlaceShipViewModel
{
    public int GameId { get; set; }
    public int ShipId { get; set; }
    public ShipType ShipType { get; set; }
    public string? ShipTypeText { get; set; }
    public int ShipSize { get; set; }
    public int SelectedRow { get; set; }
    public int SelectedColumn { get; set; }
    public List<List<CellViewModel>> Board { get; set; }

    public PlaceShipViewModel()
    {
        Board = new List<List<CellViewModel>>();
        for (int i = 0; i < 12; i++)
        {
            var row = new List<CellViewModel>();
            for (int j = 0; j < 12; j++)
            {
                row.Add(new CellViewModel { Row = i, Column = j, IsOccupied = false });
            }
            Board.Add(row);
        }
    }
}