using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class ShipRepository(FakeBookDbContext context) : GenericRepository<Ship>(context), IShipRepository
{
    public async Task<List<Ship>> GetShipsByGameAndOwnerAsync(int gameId, string ownerId)
    {
        return await _entities
            .Include(s => s.Positions)
            .Where(s => s.GameId == gameId && s.OwnerId == ownerId)
            .ToListAsync();
    }

    public async Task<Ship?> GetShipWithPositionsAsync(int shipId)
    {
        return await _entities
            .Include(s => s.Positions)
            .FirstOrDefaultAsync(s => s.Id == shipId);
    }

    public async Task<bool> AllShipsPositionedAsync(int gameId, string userId)
    {
        var ships = await _entities
            .Include(s => s.Positions)
            .Where(s => s.GameId == gameId && s.OwnerId == userId)
            .ToListAsync();

        // Debe tener 5 barcos
        if (ships.Count != 5)
            return false;

        // Todos los barcos deben tener posiciones
        return ships.All(s => s.Positions!.Count == s.Size);
    }

    public async Task<int> GetDestroyedShipsCountAsync(int gameId, string userId)
    {
        return await _entities
            .CountAsync(s => s.GameId == gameId && s.OwnerId == userId && s.IsDestroyed);
    }
}