using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class Attack : BaseEntity
{ 
    
    public int GameId { get; set; }
    public string AttackerId { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Column { get; set; }
    public bool IsHit { get; set; }
    public int? HitShipId { get; set; }

    // Navigate
    public BattleshipGame? Game { get; set; }
    public User? Attacker { get; set; }
    public Ship? HitShip { get; set; }
}