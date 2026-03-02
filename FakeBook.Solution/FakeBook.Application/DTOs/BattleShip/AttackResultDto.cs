namespace FakeBook.Application.DTOs.BattleShip;

public class AttackResultDto
{
    public bool IsHit { get; set; }
    public bool ShipDestroyed { get; set; }
    public bool GameFinished { get; set; }
    public string WinnerId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}