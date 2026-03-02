namespace FakeBook.Application.DTOs.Register;

public class LoginDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool HasError { get; set; }
    public string Error { get; set; } = string.Empty;
    public string UserId  { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}