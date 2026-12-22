using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class MaterialeUtilizzatoDto
    {
        public int Id { get; set; }
        public int MaterialeId { get; set; }
        public string Codice { get; set; } = string.Empty;
        public string Materiale { get; set; } = string.Empty;
        public decimal Quantita { get; set; }
        public string UnitaMisura { get; set; } = string.Empty;
        public decimal? PrezzoUnitarioStorico { get; set; }

        public static List<MaterialeUtilizzatoDto> Da(Operazione operazione, bool conPrezzi = true) =>
            operazione.MaterialiUtilizzati
                .OrderBy(m => m.Id)
                .Select(m => Da(m, conPrezzi))
                .ToList();

        private static MaterialeUtilizzatoDto Da(MaterialeUtilizzato riga, bool conPrezzi) => new()
        {
            Id = riga.Id,
            MaterialeId = riga.MaterialeId,
            Codice = riga.Materiale.Codice,
            Materiale = riga.Materiale.Nome,
            Quantita = riga.Quantita,
            UnitaMisura = riga.Materiale.UnitaMisura,
            PrezzoUnitarioStorico = conPrezzi ? riga.PrezzoUnitarioStorico : null
        };
    }
}
