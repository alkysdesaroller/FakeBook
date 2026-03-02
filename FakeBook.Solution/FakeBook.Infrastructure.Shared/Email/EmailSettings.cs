using Microsoft.Extensions.Options;

namespace FakeBook.Infrastructure.Shared.Email;

public class EmailSettings : IOptions<EmailSettings>
{
    private IOptions<EmailSettings> _optionsImplementation = null!;
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; } 
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;  
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public EmailSettings Value => _optionsImplementation.Value;
}