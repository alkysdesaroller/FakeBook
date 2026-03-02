using FakeBook.Domain.Entities;

namespace FakeBook.Application.Interfaces;

public interface IUserRepository
{
    Task<User> GetByIdAsync(string id);
    Task<User> GetByUsernameAsync(string username);
    Task<User> GetByEmailAsync(string email);
    Task<List<User>> GetAllActiveUsersAsync();
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> EmailExistsAsync(string email);
}