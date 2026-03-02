using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IBattleshipGameRepository : IGenericRepository<BattleshipGame>
{
    Task<List<BattleshipGame>> GetActiveGamesByUserAsync(string userId);
    Task<List<BattleshipGame>> GetFinishedGamesByUserAsync(string userId);
    Task<BattleshipGame?> GetGameWithDetailsAsync(int gameId);
    Task<bool> HasActiveGameBetweenUsersAsync(string user1Id, string user2Id);
    Task<int> GetTotalGamesPlayedAsync(string userId);
    Task<int> GetGamesWonAsync(string userId);
    Task<int> GetGamesLostAsync(string userId);
    Task<List<BattleshipGame>> GetAbandonedGamesAsync();
}