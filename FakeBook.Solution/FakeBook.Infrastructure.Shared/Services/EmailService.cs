using FakeBook.Application.DTOs.Email;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Infrastructure.Shared.Email;
using FakeBook.Infrastructure.Shared.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;


namespace FakeBook.Infrastructure.Shared.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings settings = null!;
    private readonly string _baseurl;

    public EmailService(IOptions<EmailSettings> emailSettings, IOptions<ApplicationSettings> appSettings)
    {
        emailSettings = emailSettings.Value;
        _baseurl = appSettings.Value.BaseUrl;
    }

    public async Task SendAsync(EmailRequestDto request)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(request.To));
            email.Subject = request.Subject;

            var builder = new BodyBuilder
            {
                HtmlBody = request.Body
            };

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(settings.SmtpServer, settings.SmtpPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(settings.Username, settings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
        catch (Exception e)
        {
            throw new Exception($"Error al enviar correo: {e.Message}");
        }
    }

    public async Task SendActivationEmailAsync(string toEmail, string username, string token)
    {
        string activationLink = $"{_baseurl}/Account/ActivateAccount?token={token}";

        string htmlBody = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f4f4f4; padding: 20px; }}
                        .button {{ 
                            display: inline-block; 
                            padding: 10px 20px; 
                            background-color: #4CAF50; 
                            color: white; 
                            text-decoration: none; 
                            border-radius: 5px; 
                            margin: 20px 0;
                        }}
                        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #777; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>¡Bienvenido a FakeBook!</h1>
                        </div>
                        <div class='content'>
                            <p>Hola <strong>{username}</strong>,</p>
                            <p>Gracias por registrarte en FakeBook. Para activar tu cuenta, haz clic en el siguiente botón:</p>
                            <div style='text-align: center;'>
                                <a href='{activationLink}' class='button'>Activar mi cuenta</a>
                            </div>
                            <p>O copia y pega el siguiente enlace en tu navegador:</p>
                            <p><a href='{activationLink}'>{activationLink}</a></p>
                            <p>Este enlace expirará en 24 horas.</p>
                            <p>Si no solicitaste esta cuenta, puedes ignorar este correo.</p>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2025 FakeBook. Todos los derechos reservados.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

        var request = new EmailRequestDto
        {
            To = toEmail,
            Subject = "Activa tu cuenta de FakeBook",
            Body = htmlBody
        };

        await SendAsync(request);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string username, string token)
    {
        string resetLink = $"{_baseurl}/Account/ResetPasswordViewModel?token={token}";

        string htmlBody = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #FF5722; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f4f4f4; padding: 20px; }}
                        .button {{ 
                            display: inline-block; 
                            padding: 10px 20px; 
                            background-color: #FF5722; 
                            color: white; 
                            text-decoration: none; 
                            border-radius: 5px; 
                            margin: 20px 0;
                        }}
                        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #777; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Restablecer Contraseña</h1>
                        </div>
                        <div class='content'>
                            <p>Hola <strong>{username}</strong>,</p>
                            <p>Recibimos una solicitud para restablecer la contraseña de tu cuenta de FakeBook.</p>
                            <p>Para crear una nueva contraseña, haz clic en el siguiente botón:</p>
                            <div style='text-align: center;'>
                                <a href='{resetLink}' class='button'>Restablecer Contraseña</a>
                            </div>
                            <p>O copia y pega el siguiente enlace en tu navegador:</p>
                            <p><a href='{resetLink}'>{resetLink}</a></p>
                            <p>Este enlace expirará en 2 horas.</p>
                            <p>Si no solicitaste restablecer tu contraseña, puedes ignorar este correo de forma segura.</p>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2025 FakeBook. Todos los derechos reservados.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

        var request = new EmailRequestDto
        {
            To = toEmail,
            Subject = "Restablece tu contraseña de FakeBook",
            Body = htmlBody
        };

        await SendAsync(request);
    }
}

