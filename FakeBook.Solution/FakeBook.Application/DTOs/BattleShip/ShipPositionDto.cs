namespace FakeBook.Application.DTOs.BattleShip;

public class ShipPositionDto
{
    public int Id { get; set; }
    public int ShipId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public bool IsHit { get; set; }
}