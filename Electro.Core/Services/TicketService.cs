using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class TicketService : ITicketService
    {
        private const int TentativiCodice = 50;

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

        public async Task<ServiceResponse<TicketElencoDto>> Apri(ClaimsPrincipal chiamante, NuovoTicketDto dto)
        {
            var impianto = await _context.Impianti.AsNoTracking()
                .VisibiliA(chiamante)
                .FirstOrDefaultAsync(i => i.Id == dto.ImpiantoId);
            var tipologia = await _context.TicketAnagrafiche.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == dto.TipologiaId);

            var errori = dto.Controlla(impianto, tipologia);

            if (errori.Count > 0)
                return ServiceResponse<TicketElencoDto>.NonValido(errori);

            var ticket = new Ticket { UtenteCreatoreId = chiamante.IdUtente() };
            dto.ApplicaA(ticket);
            await SalvaConCodice(ticket);

            return ServiceResponse<TicketElencoDto>.Riuscito(
                await _context.Tickets.Where(t => t.Id == ticket.Id).Select(TicketElencoDto.Da).FirstAsync(),
                "Richiesta aperta");
        }

        private async Task SalvaConCodice(Ticket ticket)
        {
            _context.Tickets.Add(ticket);

            for (var tentativo = 1; ; tentativo++)
            {
                var ultimo = await _context.Tickets.Progressivi().FirstOrDefaultAsync();
                ticket.Codice = CodiceTicket.Successivo(ticket.DataCreazione, ultimo);

                try
                {
                    await _context.SaveChangesAsync();
                    return;
                }
                catch (DbUpdateException ex) when (ex.ViolaUnicita() && tentativo < TentativiCodice)
                {
                    continue;
                }
            }
        }
    }
}
