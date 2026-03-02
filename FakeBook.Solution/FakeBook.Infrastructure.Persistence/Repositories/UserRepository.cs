using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class UserRepository(FakeBookDbContext context) : IUserRepository
{
    private readonly FakeBookDbContext _context = context;

    public async Task<User> GetByIdAsync(string id)
    {
        return (await _context.Users.FindAsync(id))!;
    }

    public async Task<User> GetByUsernameAsync(string username)
    {
        return (await _context.Users
            .FirstOrDefaultAsync(u => u.UserName == username))!;
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return (await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email))!;
    }

    public async Task<List<User>> GetAllActiveUsersAsync()
    {
        return await _context.Users
            .Where(u => u.EmailConfirmed)
            .ToListAsync();
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.UserName == username);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }
}