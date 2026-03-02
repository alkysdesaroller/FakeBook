using AutoMapper;
using FakeBook.Application.DTOs.Register;
using FakeBook.Application.Helpers;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.ViewModels;
using FakeBook.Application.ViewModels.Login;
using FakeBook.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FakeBook_.Controllers;

public class LoginController(
    IAccountService accountService,
    IMapper mapper,
    UserManager<User> userManager,
    SignInManager<User> signInManager)
    : Controller
{
    #region LOGIN

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            // Si ya está autenticado, redirigir al Home
            User? userSession = await userManager.GetUserAsync(User);

            if (userSession != null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            // Si ya está autenticado, redirigir al Home
            User? userSession = await userManager.GetUserAsync(User);

            if (userSession != null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = mapper.Map<LoginDto>(vm);
            var result = await accountService.LoginAsync(dto);

            if (result.HasError)
            {
                vm.HasError = true;
                vm.Error = result.Error;
                return View(vm);
            }

            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        #endregion

        #region REGISTER

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            User? userSession = await userManager.GetUserAsync(User);

            if (userSession != null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Validar y subir foto de perfil
            if (vm.ProfilePictureFile != null)
            {
                if (!FileHelper.IsValidImage(vm.ProfilePictureFile))
                {
                    vm.HasError = true;
                    vm.Error = "El archivo debe ser una imagen válida (jpg, jpeg, png, gif)";
                    return View(vm);
                }

                if (!FileHelper.IsValidImageSize(vm.ProfilePictureFile, 10))
                {
                    vm.HasError = true;
                    vm.Error = "La imagen no debe superar los 5MB";
                    return View(vm);
                }
            }

            var dto = mapper.Map<RegisterDto>(vm);

            // Subir imagen ANTES de registrar
            if (vm.ProfilePictureFile != null)
            {
                dto.ProfilePicture = await FileHelper.UploadFileAsync(vm.ProfilePictureFile, "profiles");
            }

            var result = await accountService.RegisterAsync(dto);

            if (result.HasError)
            {
                vm.HasError = true;
                vm.Error = result.Error;

                // Eliminar imagen si el registro falló
                if (!string.IsNullOrEmpty(dto.ProfilePicture))
                {
                    FileHelper.DeleteFile(dto.ProfilePicture);
                }

                return View(vm);
            }

            return RedirectToAction(nameof(RegisterSuccess));
        }

        [HttpGet]
        public IActionResult RegisterSuccess()
        {
            return View();
        }

        #endregion

        #region ACTIVATE ACCOUNT

        [HttpGet]
        public async Task<IActionResult> ActivateAccount(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction(nameof(Login));
            }

            var result = await accountService.ActivateAccountAsync(token);

            ViewBag.Success = result;

            if (result)
            {
                ViewBag.Message = "Tu cuenta ha sido activada exitosamente. Ya puedes iniciar sesión.";
            }
            else
            {
                ViewBag.Message = "El enlace de activación es inválido o ha expirado.";
            }

            return View();
        }

        #endregion

        #region FORGOT PASSWORD

        [HttpGet]
        public async Task<IActionResult> ForgotPassword()
        {
            User? userSession = await userManager.GetUserAsync(User);

            if (userSession != null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = mapper.Map<ForgotPasswordDto>(vm);
            var result = await accountService.ForgotPasswordAsync(dto);

            if (!result)
            {
                vm.HasError = true;
                vm.Error = "No se encontró un usuario con ese nombre de usuario";
                return View(vm);
            }

            return RedirectToAction(nameof(ForgotPasswordSuccess));
        }

        [HttpGet]
        public IActionResult ForgotPasswordSuccess()
        {
            return View();
        }

        #endregion

        #region RESET PASSWORD

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction(nameof(Login));
            }

            return View(new ResetPasswordViewModel { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = mapper.Map<ResetPasswordDto>(vm);
            var result = await accountService.ResetPasswordAsync(dto);

            if (!result)
            {
                vm.HasError = true;
                vm.Error = "El enlace es inválido o ha expirado";
                return View(vm);
            }

            return RedirectToAction(nameof(ResetPasswordSuccess));
        }

        [HttpGet]
        public IActionResult ResetPasswordSuccess()
        {
            return View();
        }

        #endregion

        #region LOGOUT

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToRoute(new { controller = "Login", action = "Login" });
        }

        #endregion

        #region ACCESS DENIED

        [HttpGet]
        public async Task<IActionResult> AccessDenied()
        {
            User? userSession = await userManager.GetUserAsync(User);

            if (userSession != null)
            {
                ViewBag.CurrentUsername = userSession.UserName;
                return View();
            }

            return RedirectToRoute(new { controller = "Login", action = "Login" });
        }

        #endregion
    }
