using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class UserTokenRepository(FakeBookDbContext context)
    : GenericRepository<UserToken>(context), IUserTokenRepository
{
    public async Task<UserToken?> GetByTokenAsync(string token)
    {
        return await _entities
            .Include(ut => ut.User)
            .FirstOrDefaultAsync(ut => ut.Token == token);
    }

    public async Task<UserToken?> GetValidTokenAsync(string token)
    {
        return await _entities
            .Include(ut => ut.User)
            .FirstOrDefaultAsync(ut => ut.Token == token &&
                                       !ut.IsUsed &&
                                       ut.ExpirationDate > DateTime.Now);
    }

    public async Task InvalidateTokenAsync(string token)
    {
        var userToken = await _entities.FirstOrDefaultAsync(ut => ut.Token == token);
        if (userToken != null)
        {
            userToken.IsUsed = true;
            await context.SaveChangesAsync();
        }
    }
}