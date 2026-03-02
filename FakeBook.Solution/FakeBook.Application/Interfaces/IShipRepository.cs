using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IShipRepository : IGenericRepository<Ship>
{
    Task<List<Ship>> GetShipsByGameAndOwnerAsync(int gameId, string ownerId);
    Task<Ship?> GetShipWithPositionsAsync(int shipId);
    Task<bool> AllShipsPositionedAsync(int gameId, string userId);
    Task<int> GetDestroyedShipsCountAsync(int gameId, string userId);
}