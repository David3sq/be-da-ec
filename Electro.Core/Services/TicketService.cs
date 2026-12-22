using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class TicketService : ITicketService
    {
        private readonly ElectroContext _context;

        public TicketService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<PaginaDto<TicketElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroTicketDto filtro)
        {
            var query = filtro.Applica(_context.Tickets.AsNoTracking().VisibiliA(chiamante));
            var pagina = filtro.Pagina ?? 1;
            var totale = await query.CountAsync();

            return new ServiceResponse<PaginaDto<TicketElencoDto>>
            {
                Data = new PaginaDto<TicketElencoDto>
                {
                    Elementi = await query.Pagina(pagina).Select(TicketElencoDto.Da).ToListAsync(),
                    Pagina = pagina,
                    Totale = totale
                },
                Message = totale == 0 ? "Nessun ticket trovato" : "Ticket trovati"
            };
        }
    }
}
