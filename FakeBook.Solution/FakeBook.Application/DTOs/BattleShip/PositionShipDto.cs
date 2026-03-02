using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip;

public class PositionShipDto
{
    public int GameId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ShipType ShipType { get; set; }
    public int StartRow { get; set; }
    public int StartColumn { get; set; }
    public Direction Direction { get; set; }
}