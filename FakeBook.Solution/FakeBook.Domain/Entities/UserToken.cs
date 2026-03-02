using FakeBook.Domain.Common;

namespace FakeBook.Domain.Entities;

public class UserToken : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public bool IsUsed { get; set; }

    // Navegación
    public User? User { get; set; }
}