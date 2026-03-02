using FakeBook.Application.Helpers;
using FakeBook.Application.ViewModels.Profile;
using FakeBook.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FakeBook_.Controllers;

 [Authorize]
    public class ProfileController(UserManager<User> userManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var viewModel = new EditProfileViewModel
            {
                FirstName = user.Name,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber!,
                CurrentProfilePicture = user.ProfilePicture!
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditProfileViewModel vm)
        {
            // Validar que todos los campos requeridos estén llenos (excepto contraseña y foto)
            if (string.IsNullOrWhiteSpace(vm.FirstName) || 
                string.IsNullOrWhiteSpace(vm.LastName) || 
                string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                vm.HasError = true;
                vm.Error = "Todos los campos son requeridos excepto la foto de perfil y contraseña";
                return View(vm);
            }

            // Si hay contraseña, validar que coincidan
            if (!string.IsNullOrWhiteSpace(vm.Password))
            {
                if (vm.Password != vm.ConfirmPassword)
                {
                    vm.HasError = true;
                    vm.Error = "Las contraseñas no coinciden";
                    return View(vm);
                }
            }

            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Login");
            }

            // Validar teléfono
            if (!System.Text.RegularExpressions.Regex.IsMatch(vm.PhoneNumber, @"^\d{3}-\d{3}-\d{4}$"))
            {
                vm.HasError = true;
                vm.Error = "El formato del teléfono debe ser 809-000-0000";
                return View(vm);
            }

            // Actualizar datos básicos
            user.Name = vm.FirstName;
            user.LastName = vm.LastName;
            user.PhoneNumber = vm.PhoneNumber;

            // Actualizar foto si se proporcionó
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

                // Subir nueva imagen y eliminar la anterior
                user.ProfilePicture = await FileHelper.UploadFileAsync(
                    vm.ProfilePictureFile, 
                    "profiles", 
                    user.ProfilePicture!
                );
            }

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                vm.HasError = true;
                vm.Error = "Error al actualizar el perfil";
                return View(vm);
            }

            // Actualizar contraseña si se proporcionó
            if (!string.IsNullOrWhiteSpace(vm.Password))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await userManager.ResetPasswordAsync(user, token, vm.Password);

                if (!passwordResult.Succeeded)
                {
                    vm.HasError = true;
                    vm.Error = "Error al cambiar la contraseña";
                    return View(vm);
                }
            }

            TempData["Success"] = "Perfil actualizado exitosamente";
            return RedirectToAction("Index", "Home");
        }
    }