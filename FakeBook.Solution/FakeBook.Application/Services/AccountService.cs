using AutoMapper;
using FakeBook.Application.DTOs.Register;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace FakeBook.Application.Services;

public class AccountService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IMapper mapper,
    IEmailService emailService,
    IUserTokenRepository tokenRepository) : IAccountService
{
    public async Task<RegisterResponse> RegisterAsync(RegisterDto dto)
        {
            var response = new RegisterResponse();

            // Validar que el usuario no existe
            var existingUser = await userManager.FindByNameAsync(dto.Username);
            if (existingUser != null)
            {
                response.HasError = true;
                response.Error = "El nombre de usuario ya está en uso";
                return response;
            }

            // Validar que el email no existe
            var existingEmail = await userManager.FindByEmailAsync(dto.Email);
            if (existingEmail != null)
            {
                response.HasError = true;
                response.Error = "El correo electrónico ya está registrado";
                return response;
            }

            // Crear usuario
            var user = mapper.Map<User>(dto);
            var result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = string.Join(", ", result.Errors.Select(e => e.Description));
                return response;
            }

            // Generar token de activación
            var token = Guid.NewGuid().ToString();
            var userToken = new UserToken
            {
                UserId = user.Id,
                Token = token,
                ExpirationDate = DateTime.Now.AddHours(24),
                IsUsed = false
            };

            await tokenRepository.AddAsync(userToken);

            // Enviar correo de activación
            try
            {
                await emailService.SendActivationEmailAsync(user.Email!, user.UserName!, token);
            }
            catch (Exception ex)
            {
                // Log error pero no fallar el registro
                response.HasError = true;
                response.Error = "Usuario creado pero hubo un error al enviar el correo de activación";
            }

            return response;
        }

        public async Task<LoginResponse> LoginAsync(LoginDto dto)
        {
            var response = new LoginResponse();

            var user = await userManager.FindByNameAsync(dto.UserName);
            if (user == null)
            {
                response.HasError = true;
                response.Error = "Usuario o contraseña incorrectos";
                return response;
            }

            if (!user.IsActive)
            {
                response.HasError = true;
                response.Error = "Tu cuenta está inactiva. Por favor, activa tu cuenta mediante el enlace enviado a tu correo electrónico";
                return response;
            }

            var result = await signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: true, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = "Usuario o contraseña incorrectos";
                return response;
            }

            response.UserId = user.Id;
            response.UserName = user.UserName!;

            return response;
        }

        public async Task<bool> ActivateAccountAsync(string token)
        {
            var userToken = await tokenRepository.GetValidTokenAsync(token);
            
            if (userToken == null)
                return false;

            var user = await userManager.FindByIdAsync(userToken.UserId);
            if (user == null)
                return false;

            user.IsActive = true;
            await userManager.UpdateAsync(user);

            // Marcar token como usado
            await tokenRepository.InvalidateTokenAsync(token);

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userManager.FindByNameAsync(dto.Username);
            if (user == null)
                return false;

            // Desactivar usuario temporalmente
            user.IsActive = false;
            await userManager.UpdateAsync(user);

            // Generar token
            var token = Guid.NewGuid().ToString();
            var userToken = new UserToken
            {
                UserId = user.Id,
                Token = token,
                ExpirationDate = DateTime.Now.AddHours(2),
                IsUsed = false
            };

            await tokenRepository.AddAsync(userToken);

            // Enviar correo
            try
            {
                await emailService.SendPasswordResetEmailAsync(user.Email!, user.UserName!, token);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var userToken = await tokenRepository.GetValidTokenAsync(dto.Token);
            
            if (userToken == null)
                return false;

            var user = await userManager.FindByIdAsync(userToken.UserId);
            if (user == null)
                return false;

            // Remover contraseña anterior
            await userManager.RemovePasswordAsync(user);

            // Agregar nueva contraseña
            var result = await userManager.AddPasswordAsync(user, dto.Password);
            
            if (!result.Succeeded)
                return false;

            // Reactivar usuario
            user.IsActive = true;
            await userManager.UpdateAsync(user);

            // Marcar token como usado
            await tokenRepository.InvalidateTokenAsync(dto.Token);

            return true;
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }
}