namespace FakeBook.Application.ViewModels.BattleShip;

public class MyBoardCellViewModel
{
    public int Row { get; set; }
    public int Column { get; set; }
    public bool HasShip { get; set; }
    public bool IsHit { get; set; }
}