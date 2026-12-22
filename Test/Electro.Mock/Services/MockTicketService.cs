using Electro.Domain.Dto;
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
    }
}
