using System.ComponentModel.DataAnnotations;

namespace FakeBook.Application.ViewModels.Reply;

public class CreateReplyViewModel
{
    [Required(ErrorMessage = "La respuesta es requerida")]
    [StringLength(2000, ErrorMessage = "La respuesta no puede exceder los 2000 caracteres")]
    public string Content { get; set; } = string.Empty;

    public int CommentId { get; set; }
    public string UserId { get; set; } = string.Empty;
}