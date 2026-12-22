using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockTicketService : ITicketService
    {
        private readonly MockDataStore _db;

        public MockTicketService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<PaginaDto<TicketElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroTicketDto filtro)
        {
            lock (_db.Sync)
            {
                var query = filtro.Applica(_db.Tickets.AsQueryable().VisibiliA(chiamante));
                var pagina = filtro.Pagina ?? 1;
                var totale = query.Count();

                return Task.FromResult(new ServiceResponse<PaginaDto<TicketElencoDto>>
                {
                    Data = new PaginaDto<TicketElencoDto>
                    {
                        Elementi = query.Pagina(pagina).Select(TicketElencoDto.Da).ToList(),
                        Pagina = pagina,
                        Totale = totale
                    },
                    Message = totale == 0 ? "Nessun ticket trovato" : "Ticket trovati"
                });
            }
        }

        private void SalvaConCodice(Ticket ticket)
        {
            var ultimo = _db.Tickets.AsQueryable().Progressivi().FirstOrDefault();

            ticket.Id = _db.Tickets.Count == 0 ? 1 : _db.Tickets.Max(t => t.Id) + 1;
            ticket.Codice = CodiceTicket.Successivo(ticket.DataCreazione, ultimo);
            _db.Tickets.Add(ticket);
        }
    }
}
