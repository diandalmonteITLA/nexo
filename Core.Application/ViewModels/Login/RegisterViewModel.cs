using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.Login
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ingresa tu nombre.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu apellido.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa una contraseña.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma tu contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu número de teléfono.")]
        [Phone(ErrorMessage = "Ingresa un número de teléfono válido.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona el tipo de cuenta.")]
        public string Role { get; set; } = string.Empty;
    }
}
