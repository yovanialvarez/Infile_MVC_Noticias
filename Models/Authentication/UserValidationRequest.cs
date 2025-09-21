using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.Authentication
{
    public class UserValidationRequest
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string Username { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatorio.")]
        public string Password { get; set; } = string.Empty;
    }
}
