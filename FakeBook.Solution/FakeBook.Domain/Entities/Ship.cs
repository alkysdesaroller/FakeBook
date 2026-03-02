using FakeBook.Domain.Common;
using FakeBook.Domain.Enums;

namespace FakeBook.Domain.Entities;

public class Ship : BaseEntity
{
    public int GameId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ShipType Type { get; set; }
    public int Size { get; set; }
    public bool IsDestroyed { get; set; }

    // Navigate
    public BattleshipGame? Game { get; set; }
    public User? Owner { get; set; }
    public ICollection<ShipPosition>? Positions { get; set; }
}