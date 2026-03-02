using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip;

public class ShipDto
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ShipType Type { get; set; }
    public string TypeText { get; set; } = string.Empty;
    public int Size { get; set; }
    public bool IsDestroyed { get; set; }
    public bool IsPositioned { get; set; }
    public List<ShipPositionDto>? Positions { get; set; }
}