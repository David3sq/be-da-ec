using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class RifiutaTicketDto : VersioneDto
    {
        [Required(ErrorMessage = "Il motivo del rifiuto è obbligatorio.")]
        [MaxLength(200, ErrorMessage = "Il motivo può avere al massimo {1} caratteri.")]
        public string Motivo { get; set; } = string.Empty;
    }
}
