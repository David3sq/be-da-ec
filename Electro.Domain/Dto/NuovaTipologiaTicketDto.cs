using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovaTipologiaTicketDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        [MaxLength(50, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La descrizione può avere al massimo {1} caratteri.")]
        public string? Descrizione { get; set; }

        public virtual void ApplicaA(TicketAnagrafica tipologia)
        {
            tipologia.Nome = Nome.Trim();
            tipologia.Descrizione = string.IsNullOrWhiteSpace(Descrizione) ? null : Descrizione.Trim();
        }
    }
}
