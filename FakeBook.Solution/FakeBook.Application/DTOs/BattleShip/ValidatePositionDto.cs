using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip;

public class ValidatePositionDto
{
    public int GameId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int StartRow { get; set; }
    public int StartColumn { get; set; }
    public Direction Direction { get; set; }
    public int ShipSize { get; set; }
}

public class ValidatePositionResponse
{
    public bool IsValid { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}