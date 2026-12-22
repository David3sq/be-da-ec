using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class OperazioneDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Descrizione { get; set; } = string.Empty;
        public DateOnly? DataIntervento { get; set; }
        public DateTime? DataCompletamento { get; set; }
        public decimal? CostoManodopera { get; set; }
        public string? Note { get; set; }
        public List<MaterialeUtilizzatoDto> Materiali { get; set; } = [];
        public byte[] RowVersion { get; set; } = [];

        public static OperazioneDto Da(Operazione operazione, bool conNote = true, bool conPrezzi = true) => new()
        {
            Id = operazione.Id,
            TicketId = operazione.TicketId,
            Descrizione = operazione.Descrizione,
            DataIntervento = operazione.DataIntervento is { } data ? DateOnly.FromDateTime(data) : null,
            DataCompletamento = operazione.DataCompletamento,
            CostoManodopera = conPrezzi ? operazione.CostoManodopera : null,
            Note = conNote ? operazione.Note : null,
            Materiali = MaterialeUtilizzatoDto.Da(operazione, conPrezzi),
            RowVersion = operazione.RowVersion
        };
    }
}
