namespace FakeBook.Application.DTOs.BattleShip;

public class AttackDto
{
    public int GameId { get; set; }
    public string AttackerId { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Column { get; set; }
}