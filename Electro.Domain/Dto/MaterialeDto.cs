using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class MaterialeDto
    {
        public int Id { get; set; }
        public string Codice { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Descrizione { get; set; }
        public decimal PrezzoUnitario { get; set; }
        public string UnitaMisura { get; set; } = string.Empty;
        public bool IsAttivo { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public static MaterialeDto Da(Materiale materiale) => new()
        {
            Id = materiale.Id,
            Codice = materiale.Codice,
            Nome = materiale.Nome,
            Descrizione = materiale.Descrizione,
            PrezzoUnitario = materiale.PrezzoUnitario,
            UnitaMisura = materiale.UnitaMisura,
            IsAttivo = materiale.IsAttivo,
            RowVersion = materiale.RowVersion
        };
    }
}
