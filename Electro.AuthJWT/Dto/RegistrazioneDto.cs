using Electro.Domain.Shared;
using System.ComponentModel.DataAnnotations;

namespace Electro.AuthJWT.Dto
{
    public class RegistrazioneDto
    {
        [Required(ErrorMessage = "L'email è obbligatoria.")]
        [MaxLength(100, ErrorMessage = "L'email può avere al massimo {1} caratteri.")]
        [RegularExpression(RegoleUtente.FormatoEmail, ErrorMessage = "L'email non è valida.")]
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
