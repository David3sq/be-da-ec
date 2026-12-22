using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovaOperazioneDto
    {
        [Required(ErrorMessage = "La descrizione è obbligatoria.")]
        [MaxLength(200, ErrorMessage = "La descrizione può avere al massimo {1} caratteri.")]
        public string Descrizione { get; set; } = string.Empty;

        public DateOnly? DataIntervento { get; set; }

        [MaxLength(200, ErrorMessage = "Le note possono avere al massimo {1} caratteri.")]
        public string? Note { get; set; }

        public void ApplicaA(Operazione operazione)
        {
            operazione.Descrizione = Descrizione.Trim();
            operazione.DataIntervento = DataIntervento?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            operazione.Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim();
        }
    }
}
