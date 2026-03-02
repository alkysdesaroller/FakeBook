using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class BattleshipRepository(FakeBookDbContext context) : GenericRepository<BattleshipGame>(context), IBattleshipGameRepository
{
    public async Task<List<BattleshipGame>> GetActiveGamesByUserAsync(string userId)
    {
        return await _entities
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Where(g => (g.Player1Id == userId || g.Player2Id == userId) &&
                        (g.Status == GameStatus.Setup || g.Status == GameStatus.InProgress))
            .OrderByDescending(g => g.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<BattleshipGame>> GetFinishedGamesByUserAsync(string userId)
    {
        return await _entities
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .Where(g => (g.Player1Id == userId || g.Player2Id == userId) &&
                        g.Status == GameStatus.Finished)
            .OrderByDescending(g => g.FinishedDate)
            .ToListAsync();
    }

    public async Task<BattleshipGame?> GetGameWithDetailsAsync(int gameId)
    {
        return await _entities
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(
                g => g.Winner)
            .Include(g => g.Ships)!
            .ThenInclude(s => s.Positions)
            .Include(g => g.Attacks)
            .FirstOrDefaultAsync(g => g.Id == gameId);
    }

    public async Task<bool> HasActiveGameBetweenUsersAsync(string user1Id, string user2Id)
    {
        return await _entities.AnyAsync(g =>
            ((g.Player1Id == user1Id && g.Player2Id == user2Id) ||
             (g.Player1Id == user2Id && g.Player2Id == user1Id)) &&
            (g.Status == GameStatus.Setup || g.Status == GameStatus.InProgress));
    }

    public async Task<int> GetTotalGamesPlayedAsync(string userId)
    {
        return await _entities
            .CountAsync(g => (g.Player1Id == userId || g.Player2Id == userId) &&
                             g.Status == GameStatus.Finished);
    }

    public async Task<int> GetGamesWonAsync(string userId)
    {
        return await _entities
            .CountAsync(g => g.WinnerId == userId && g.Status == GameStatus.Finished);
    }

    public async Task<int> GetGamesLostAsync(string userId)
    {
        return await _entities
            .CountAsync(g => (g.Player1Id == userId || g.Player2Id == userId) &&
                             g.WinnerId != userId && g.WinnerId != null &&
                             g.Status == GameStatus.Finished);
    }

    public async Task<List<BattleshipGame>> GetAbandonedGamesAsync()
    {
        var timeoutDate = DateTime.Now.AddHours(-48);
            
        return await _entities
            .Where(g => g.Status == GameStatus.InProgress &&
                        g.LastActivityDate < timeoutDate)
            .ToListAsync();
    }
}