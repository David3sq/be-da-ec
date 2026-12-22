using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AggiornaTipologiaTicketDto : NuovaTipologiaTicketDto
    {
        [Required(ErrorMessage = "Indicare se la tipologia di richiesta è attiva.")]
        public bool? IsAttivo { get; set; }

        public override void ApplicaA(TicketAnagrafica tipologia)
        {
            base.ApplicaA(tipologia);
            tipologia.IsAttivo = IsAttivo.GetValueOrDefault();
        }
    }
}
