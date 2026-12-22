using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class ConfermaImportoDto : VersioneDto, IValidatableObject
    {
        [Range(typeof(decimal), "0", "99999999", ErrorMessage = "L'importo deve essere compreso tra {1} e {2}.")]
        public decimal? Importo { get; set; }

        [MaxLength(200, ErrorMessage = "La nota può avere al massimo {1} caratteri.")]
        public string? Nota { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Importo is { } importo && decimal.Round(importo, 2) != importo)
                yield return new ValidationResult("L'importo può avere al massimo 2 decimali.", [nameof(Importo)]);
        }
    }
}
