using System.ComponentModel.DataAnnotations;

namespace FakeBook.Application.ViewModels.Comment;

public class CreateCommentViewModel
{
    [Required(ErrorMessage = "El comentario es requerido")]
    [StringLength(2000, ErrorMessage = "El comentario no puede exceder los 2000 caracteres")]
    public string Content { get; set; } = string.Empty;

    public int PostId { get; set; }
    public string UserId { get; set; }  = string.Empty;
}