using Microsoft.AspNetCore.Identity;

namespace FakeBook.Infrastructure.Identity.Entities;

public class UserApp :  IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; } = string.Empty;
}