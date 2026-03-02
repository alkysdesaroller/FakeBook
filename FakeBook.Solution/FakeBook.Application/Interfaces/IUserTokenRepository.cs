using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IUserTokenRepository : IGenericRepository<UserToken>
{
    Task<UserToken?> GetByTokenAsync(string token);
    Task<UserToken?> GetValidTokenAsync(string token);
    Task InvalidateTokenAsync(string token);
}