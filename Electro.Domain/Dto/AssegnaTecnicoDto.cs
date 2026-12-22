using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AssegnaTecnicoDto
    {
        [Required(ErrorMessage = "Il tecnico è obbligatorio.")]
        public int? UtenteId { get; set; }
    }
}
