using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovoImpiantoDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        [MaxLength(50, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La descrizione può avere al massimo {1} caratteri.")]
        public string? Descrizione { get; set; }

        [MaxLength(200, ErrorMessage = "L'indirizzo può avere al massimo {1} caratteri.")]
        public string? IndirizzoInstallazione { get; set; }

        [Required(ErrorMessage = "La data di installazione è obbligatoria.")]
        public DateOnly? DataInstallazione { get; set; }

        [Required(ErrorMessage = "Il tipo di impianto è obbligatorio.")]
        public int? TipoImpiantoId { get; set; }

        [Required(ErrorMessage = "Il proprietario è obbligatorio.")]
        public int? ProprietarioId { get; set; }

        public void ApplicaA(Impianto impianto)
        {
            impianto.Nome = Nome.Trim();
            impianto.Descrizione = string.IsNullOrWhiteSpace(Descrizione) ? null : Descrizione.Trim();
            impianto.IndirizzoInstallazione = string.IsNullOrWhiteSpace(IndirizzoInstallazione) ? null : IndirizzoInstallazione.Trim();
            impianto.DataInstallazione = DataInstallazione.GetValueOrDefault().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            impianto.TipoImpiantoId = TipoImpiantoId.GetValueOrDefault();
            impianto.ProprietarioId = ProprietarioId.GetValueOrDefault();
        }
    }
}
