using System.ComponentModel.DataAnnotations;

namespace MVC_Dz9.Models;

public class Note
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть заголовок")]
    public string Title { get; set; } = "";

    public string? Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int UserId { get; set; }
    public User? User { get; set; }
}
