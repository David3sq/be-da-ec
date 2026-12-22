using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Shared
{
    public record ConfermaPagamento(string Riferimento, int TicketId, decimal Importo, DateTimeOffset Istante)
    {
        public Pagamento NuovoPagamento() => new()
        {
            Metodo = MetodoPagamento.Online,
            Importo = Importo,
            Data = OraItaliana.Giorno(Istante).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            Riferimento = Riferimento
        };
    }
}
