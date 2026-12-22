using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Electro.Domain.Dto
{
    public class NuovoPagamentoDto : IValidatableObject
    {
        [Required(ErrorMessage = "Il metodo di pagamento è obbligatorio.")]
        [EnumDataType(typeof(MetodoPagamento), ErrorMessage = "Il metodo di pagamento non è valido.")]
        public MetodoPagamento? Metodo { get; set; }

        [Required(ErrorMessage = "L'importo è obbligatorio.")]
        [Range(typeof(decimal), "0", "99999999", MinimumIsExclusive = true, ErrorMessage = "L'importo deve essere maggiore di {1} e non superare {2}.")]
        public decimal? Importo { get; set; }

        [Required(ErrorMessage = "La data del pagamento è obbligatoria.")]
        public DateOnly? Data { get; set; }

        public byte[]? RowVersion { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Metodo == MetodoPagamento.Online)
                yield return new ValidationResult("Il metodo Online è riservato ai pagamenti fatti dall'app.", [nameof(Metodo)]);

            if (Importo is { } importo && decimal.Round(importo, 2) != importo)
                yield return new ValidationResult("L'importo può avere al massimo 2 decimali.", [nameof(Importo)]);

            if (Data > OraItaliana.Oggi())
                yield return new ValidationResult("La data del pagamento non può essere nel futuro.", [nameof(Data)]);
        }

        public Dictionary<string, string> Controlla(decimal residuo)
        {
            var errori = new Dictionary<string, string>();

            if (Importo > residuo)
                errori[nameof(Importo)] = $"L'importo supera il residuo da pagare: {residuo.ToString("N2", CultureInfo.GetCultureInfo("it-IT"))} €.";

            return errori;
        }

        public Pagamento NuovoPagamento(int registratoDaId) => new()
        {
            Metodo = Metodo.GetValueOrDefault(),
            Importo = Importo.GetValueOrDefault(),
            Data = Data.GetValueOrDefault().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            RegistratoDaId = registratoDaId
        };
    }
}
