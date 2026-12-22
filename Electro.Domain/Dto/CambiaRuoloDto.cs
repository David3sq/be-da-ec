using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class CambiaRuoloDto
    {
        [Required(ErrorMessage = "Il ruolo è obbligatorio.")]
        [AllowedValues(null, Models.Ruolo.Owner, Models.Ruolo.Admin, Models.Ruolo.Tech, Models.Ruolo.User, ErrorMessage = "Il ruolo deve essere Owner, Admin, Technician o User.")]
        public string? Ruolo { get; set; }
    }
}
