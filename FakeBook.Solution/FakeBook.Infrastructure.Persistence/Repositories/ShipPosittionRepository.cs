using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class ShipPosittionRepository(FakeBookDbContext context) : GenericRepository<ShipPosition>(context), IShipPositionRepository
{
    private readonly FakeBookDbContext _context = context;

    public async Task<bool> IsPositionOccupiedAsync(int gameId, string userId, int row, int column)
    {
        var ships = await _context.Ships
            .Where(s => s.GameId == gameId && s.OwnerId == userId)
            .Select(s => s.Id)
            .ToListAsync();

        return await _entities
            .AnyAsync(sp => ships.Contains(sp.ShipId) && 
                            sp.Row == row && 
                            sp.Column == column);
    }
    

    public async Task<ShipPosition?> GetPositionAsync(int shipId, int row, int column)
    {
        return await _entities
            .FirstOrDefaultAsync(sp => sp.ShipId == shipId && 
                                       sp.Row == row && 
                                       sp.Column == column);
    }

    public async Task<List<ShipPosition>> GetShipPositionsAsync(int shipId)
    {
        return await _entities
            .Where(sp => sp.ShipId == shipId)
            .ToListAsync();
    }
}