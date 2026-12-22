using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AggiornaTipoImpiantoDto : NuovoTipoImpiantoDto
    {
        [Required(ErrorMessage = "Indicare se il tipo di impianto è attivo.")]
        public bool? IsAttivo { get; set; }

        public override void ApplicaA(TipoImpianto tipo)
        {
            base.ApplicaA(tipo);
            tipo.IsAttivo = IsAttivo.GetValueOrDefault();
        }
    }
}
