using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovoTipoImpiantoDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        [MaxLength(50, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La descrizione può avere al massimo {1} caratteri.")]
        public string? Descrizione { get; set; }

        public virtual void ApplicaA(TipoImpianto tipo)
        {
            tipo.Nome = Nome.Trim();
            tipo.Descrizione = string.IsNullOrWhiteSpace(Descrizione) ? null : Descrizione.Trim();
        }
    }
}
