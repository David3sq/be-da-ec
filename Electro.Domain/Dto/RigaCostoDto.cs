using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class RigaCostoDto
    {
        public int OperazioneId { get; set; }
        public string Descrizione { get; set; } = string.Empty;
        public decimal Quantita { get; set; }
        public string UnitaMisura { get; set; } = string.Empty;
        public decimal PrezzoUnitario { get; set; }
        public decimal Subtotale { get; set; }

        public static RigaCostoDto Da(MaterialeUtilizzato riga) => new()
        {
            OperazioneId = riga.OperazioneId,
            Descrizione = riga.Materiale.Nome,
            Quantita = riga.Quantita,
            UnitaMisura = riga.Materiale.UnitaMisura,
            PrezzoUnitario = riga.PrezzoUnitarioStorico,
            Subtotale = decimal.Round(riga.Quantita * riga.PrezzoUnitarioStorico, 2, MidpointRounding.AwayFromZero)
        };
    }
}
