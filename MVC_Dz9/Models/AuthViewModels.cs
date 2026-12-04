using System.ComponentModel.DataAnnotations;

namespace MVC_Dz9.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Введіть логін")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введіть пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не збігаються")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Введіть логін")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введіть пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
