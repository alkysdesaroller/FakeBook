using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FakeBook.Application.ViewModels.Profile;

public class EditProfileViewModel
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [Display(Name = "Nombre")]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es requerido")]
    [Display(Name = "Apellido")]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es requerido")]
    [Display(Name = "Teléfono")]
    [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "El formato debe ser 809-000-0000")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Foto de perfil")]
    public IFormFile? ProfilePictureFile { get; set; }

    public string CurrentProfilePicture { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Nueva Contraseña (opcional)")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmar Contraseña")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public bool HasError { get; set; }
    public string Error { get; set; } = string.Empty;
}