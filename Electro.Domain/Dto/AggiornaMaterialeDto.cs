using Electro.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class AggiornaMaterialeDto : NuovoMaterialeDto
    {
        [Required(ErrorMessage = "Indicare se il materiale è attivo.")]
        public bool? IsAttivo { get; set; }

        public byte[]? RowVersion { get; set; }

        public override void ApplicaA(Materiale materiale)
        {
            base.ApplicaA(materiale);
            materiale.IsAttivo = IsAttivo.GetValueOrDefault();
        }
    }
}
