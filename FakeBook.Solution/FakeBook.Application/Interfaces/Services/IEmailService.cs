using FakeBook.Application.DTOs.Email;

namespace FakeBook.Application.Interfaces.Services;

public interface IEmailService
{
    Task SendAsync(EmailRequestDto request);
    Task SendActivationEmailAsync(string toEmail, string username, string token);
    Task SendPasswordResetEmailAsync(string toEmail, string username, string token);
}