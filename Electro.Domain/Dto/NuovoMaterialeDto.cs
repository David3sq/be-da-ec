using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovoMaterialeDto : IValidatableObject
    {
        [Required(ErrorMessage = "Il codice è obbligatorio.")]
        [MaxLength(30, ErrorMessage = "Il codice può avere al massimo {1} caratteri.")]
        public string Codice { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        [MaxLength(100, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La descrizione può avere al massimo {1} caratteri.")]
        public string? Descrizione { get; set; }

        [Required(ErrorMessage = "Il prezzo è obbligatorio.")]
        [Range(typeof(decimal), "0", "99999999999999", ErrorMessage = "Il prezzo deve essere compreso tra {1} e {2}.")]
        public decimal? PrezzoUnitario { get; set; }

        [Required(ErrorMessage = "L'unità di misura è obbligatoria.")]
        [MaxLength(10, ErrorMessage = "L'unità di misura può avere al massimo {1} caratteri.")]
        public string UnitaMisura { get; set; } = string.Empty;

        public virtual void ApplicaA(Materiale materiale)
        {
            materiale.Codice = Codice.Trim();
            materiale.Nome = Nome.Trim();
            materiale.Descrizione = string.IsNullOrWhiteSpace(Descrizione) ? null : Descrizione.Trim();
            materiale.PrezzoUnitario = PrezzoUnitario.GetValueOrDefault();
            materiale.UnitaMisura = UnitaMisura.Trim();
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PrezzoUnitario is { } prezzo && decimal.Round(prezzo, 4) != prezzo)
                yield return new ValidationResult("Il prezzo può avere al massimo 4 decimali.", [nameof(PrezzoUnitario)]);
        }
    }
}
