using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IShipPositionRepository : IGenericRepository<ShipPosition>
{
    
    Task<bool> IsPositionOccupiedAsync(int gameId, string userId, int row, int column);
    Task<ShipPosition?> GetPositionAsync(int shipId, int row, int column);
    Task<List<ShipPosition>> GetShipPositionsAsync(int shipId);
}