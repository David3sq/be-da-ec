using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class TipologiaTicketDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descrizione { get; set; }
        public bool IsAttivo { get; set; }

        public static TipologiaTicketDto Da(TicketAnagrafica tipologia) => new()
        {
            Id = tipologia.Id,
            Nome = tipologia.Nome,
            Descrizione = tipologia.Descrizione,
            IsAttivo = tipologia.IsAttivo
        };
    }
}
