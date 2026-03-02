using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip.Board;

public class BoardCellDto
{
    public int Row { get; set; }
    public int Column { get; set; }
    public CellState CellState { get; set; }
    public bool HasShip { get; set; }
    public bool IsHit { get; set; }
    public int? ShipId { get; set; }
}