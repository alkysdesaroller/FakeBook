using System.ComponentModel.DataAnnotations;
using FakeBook.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace FakeBook.Application.ViewModels.Post;

public class EditPostViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El contenido de la publicación es requerido")]
    [Display(Name = "Contenido")]
    [StringLength(5000, ErrorMessage = "El contenido no puede exceder los 5000 caracteres")]
    public string Content { get; set; } = string.Empty;

    public PostMediaType MediaType { get; set; }

    [Display(Name = "Imagen")] 
    public IFormFile? ImageFile { get; set; }

    public string CurrentImageUrl { get; set; } = string.Empty;

    [Display(Name = "URL de YouTube")]
    [Url(ErrorMessage = "La URL de YouTube no es válida")]
    public string VideoUrl { get; set; } = string.Empty;
 
    public string UserId { get; set; } = string.Empty;

    public bool HasError { get; set; }
    public string Error { get; set; } = string.Empty;

}