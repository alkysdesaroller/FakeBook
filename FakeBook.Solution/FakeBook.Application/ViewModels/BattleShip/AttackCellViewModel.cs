using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class AttackCellViewModel
{
    public int Row { get; set; }
    public int Column { get; set; }
    public CellState State { get; set; }
}

