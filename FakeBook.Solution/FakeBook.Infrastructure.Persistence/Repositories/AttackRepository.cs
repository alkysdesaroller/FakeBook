using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class AttackRepository(FakeBookDbContext context) : GenericRepository<Attack>(context), IAttackRepository
{
    public async Task<List<Attack>> GetAttacksByGameAsync(int gameId)
    {
        return await _entities
            .Include(a => a.Attacker)
            .Include(a => a.HitShip)
            .Where(a => a.GameId == gameId)
            .OrderBy(a => a.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<Attack>> GetAttacksByAttackerAsync(int gameId, string attackerId)
    {
        return await _entities
            .Include(a => a.HitShip)
            .Where(a => a.GameId == gameId && a.AttackerId == attackerId)
            .OrderBy(a => a.CreatedDate)
            .ToListAsync();
    }

    public async Task<bool> WasPositionAttackedAsync(int gameId, int row, int column)
    {
        return await _entities
            .AnyAsync(a => a.GameId == gameId && a.Row == row && a.Column == column);

    }

    public async Task<Attack?> GetAttackAtPositionAsync(int gameId, int row, int column)
    {
        return await _entities
            .FirstOrDefaultAsync(a => a.GameId == gameId && 
                                      a.Row == row && 
                                      a.Column == column);
    }
}