using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovoMaterialeUtilizzatoDto : IValidatableObject
    {
        [Required(ErrorMessage = "Il materiale è obbligatorio.")]
        public int? MaterialeId { get; set; }

        [Required(ErrorMessage = "La quantità è obbligatoria.")]
        [Range(typeof(decimal), "0", "999999", MinimumIsExclusive = true, ErrorMessage = "La quantità deve essere maggiore di {1} e non superare {2}.")]
        public decimal? Quantita { get; set; }

        public MaterialeUtilizzato CreaRiga(Materiale materiale) => new()
        {
            MaterialeId = materiale.Id,
            Materiale = materiale,
            Quantita = Quantita.GetValueOrDefault(),
            PrezzoUnitarioStorico = materiale.PrezzoUnitario
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Quantita is { } quantita && decimal.Round(quantita, 3) != quantita)
                yield return new ValidationResult("La quantità può avere al massimo 3 decimali.", [nameof(Quantita)]);
        }
    }
}
