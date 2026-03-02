using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IAttackRepository : IGenericRepository<Attack>
{ 
    Task<List<Attack>> GetAttacksByGameAsync(int gameId);
    Task<List<Attack>> GetAttacksByAttackerAsync(int gameId, string attackerId);
    Task<bool> WasPositionAttackedAsync(int gameId, int row, int column);
    Task<Attack?> GetAttackAtPositionAsync(int gameId, int row, int column);
}