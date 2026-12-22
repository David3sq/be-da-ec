using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class CompletaOperazioneDto : IValidatableObject
    {
        [Required(ErrorMessage = "Il costo della manodopera è obbligatorio.")]
        [Range(typeof(decimal), "0", "99999999", ErrorMessage = "Il costo della manodopera deve essere compreso tra {1} e {2}.")]
        public decimal? CostoManodopera { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CostoManodopera is { } costo && decimal.Round(costo, 2) != costo)
                yield return new ValidationResult("Il costo della manodopera può avere al massimo 2 decimali.", [nameof(CostoManodopera)]);
        }
    }
}
