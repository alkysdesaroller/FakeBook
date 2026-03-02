using FakeBook.Application.DTOs.Register;

namespace FakeBook.Application.Interfaces.Services;

public interface IAccountService
{
    Task<RegisterResponse> RegisterAsync(RegisterDto dto);
    Task<LoginResponse> LoginAsync(LoginDto dto);
    Task<bool> ActivateAccountAsync(string token);
    Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
    Task LogoutAsync();
}