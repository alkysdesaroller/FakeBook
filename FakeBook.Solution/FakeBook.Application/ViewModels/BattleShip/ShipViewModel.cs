using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class ShipViewModel
{
    public int Id { get; set; }
    public ShipType Type { get; set; }
    public string TypeText { get; set; } = string.Empty;
    public int Size { get; set; } 
    public bool IsPositioned { get; set; }
}