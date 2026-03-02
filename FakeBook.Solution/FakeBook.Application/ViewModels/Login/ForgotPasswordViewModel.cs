using System.ComponentModel.DataAnnotations;

namespace FakeBook.Application.ViewModels;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "El nombre de usuario es requerido")]
    [Display(Name = "Nombre de usuario")]
    public string Username { get; set; } = string.Empty;

    public bool HasError { get; set; } 
    public string Error { get; set; } = string.Empty;
}