namespace FakeBook.Application.DTOs.Register;

public class RegisterDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
}

public class RegisterResponse
{
    public bool HasError { get; set; }
    public string Error { get; set; } = string.Empty;
}