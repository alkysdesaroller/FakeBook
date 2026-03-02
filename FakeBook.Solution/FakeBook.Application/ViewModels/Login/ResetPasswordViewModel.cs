using System.ComponentModel.DataAnnotations;

namespace FakeBook.Application.ViewModels.Login;

public class ResetPasswordViewModel
{
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
    public string Password { get; set; }  = string.Empty;

    [Required(ErrorMessage = "Confirmar contraseña es requerido")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmPassword { get; set; }  = string.Empty;

    public bool HasError { get; set; }
    public string Error { get; set; }  = string.Empty;
}