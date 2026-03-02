using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class ShipPosition : BaseEntity
{
    public int ShipId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public bool IsHit { get; set; }

    // Navigate
    public Ship? Ship { get; set; }
}