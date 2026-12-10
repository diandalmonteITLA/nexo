using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.Login;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    public required string UserName { get; set; }

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    public required string Password { get; set; }
}
