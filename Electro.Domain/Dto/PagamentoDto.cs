using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;

namespace Electro.Domain.Dto
{
    public class PagamentoDto
    {
        public int Id { get; set; }
        public decimal Importo { get; set; }
        public MetodoPagamento Metodo { get; set; }
        public DateOnly Data { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public string? RegistratoDa { get; set; }
        public string? Riferimento { get; set; }

        public static List<PagamentoDto> Da(Ticket ticket, bool conAutore) =>
            ticket.Pagamenti
                .OrderBy(p => p.Data)
                .ThenBy(p => p.Id)
                .Select(p => new PagamentoDto
                {
                    Id = p.Id,
                    Importo = p.Importo,
                    Metodo = p.Metodo,
                    Data = DateOnly.FromDateTime(p.Data),
                    DataRegistrazione = p.DataRegistrazione,
                    RegistratoDa = conAutore ? p.RegistratoDa?.NomeVisibile() : null,
                    Riferimento = conAutore ? p.Riferimento : null
                })
                .ToList();
    }
}
