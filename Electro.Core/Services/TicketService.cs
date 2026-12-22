using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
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
                    Elementi = await query.Pagina(pagina).Select(TicketElencoDto.Da(conPagamento: !chiamante.ETecnico())).ToListAsync(),
                    Pagina = pagina,
                    Totale = totale
                },
                Message = totale == 0 ? "Nessun ticket trovato" : "Ticket trovati"
            };
        }

        public async Task<ServiceResponse<TicketDto>> GetDettaglio(ClaimsPrincipal chiamante, int id)
        {
            var ticket = await _context.Tickets.AsNoTracking()
                .AsSplitQuery()
                .VisibiliA(chiamante)
                .Include(t => t.TicketAnagrafica)
                .Include(t => t.Impianto.TipoImpianto)
                .Include(t => t.Impianto.Proprietario.AnagraficaUtente)
                .Include(t => t.UtenteCreatore.AnagraficaUtente)
                .Include(t => t.Operatori)
                .ThenInclude(o => o.Utente.AnagraficaUtente)
                .Include(t => t.Operazioni)
                .ThenInclude(o => o.MaterialiUtilizzati)
                .ThenInclude(m => m.Materiale)
                .Include(t => t.Pagamenti)
                .ThenInclude(p => p.RegistratoDa!.AnagraficaUtente)
                .FirstOrDefaultAsync(t => t.Id == id);

            return ticket is null
                ? await NonDisponibile<TicketDto>(id)
                : ServiceResponse<TicketDto>.Riuscito(
                    TicketDto.Da(ticket, conNoteOperazioni: !chiamante.ECliente(), conPagamento: !chiamante.ETecnico(), conAutorePagamenti: chiamante.EStaff()),
                    "Ticket trovato");
        }

        public async Task<ServiceResponse<CostiTicketDto>> GetCosti(ClaimsPrincipal chiamante, int id)
        {
            var ticket = await _context.Tickets.AsNoTracking()
                .AsSingleQuery()
                .VisibiliA(chiamante)
                .Include(t => t.Operazioni)
                .ThenInclude(o => o.MaterialiUtilizzati)
                .ThenInclude(m => m.Materiale)
                .FirstOrDefaultAsync(t => t.Id == id);

            return ticket is null
                ? await NonDisponibile<CostiTicketDto>(id)
                : ServiceResponse<CostiTicketDto>.Riuscito(CostiTicketDto.Da(ticket), "Costi calcolati");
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

            return await Riga(ticket, "Richiesta aperta");
        }

        public async Task<ServiceResponse<List<TicketElencoDto>>> GetDaApprovare()
        {
            var richieste = await _context.Tickets.AsNoTracking()
                .Where(t => t.Stato == StatoTicket.Pending)
                .OrderBy(t => t.DataCreazione)
                .ThenBy(t => t.Id)
                .Select(TicketElencoDto.Da(conPagamento: true))
                .ToListAsync();

            return ServiceResponse<List<TicketElencoDto>>.Riuscito(
                richieste,
                richieste.Count == 0 ? "Nessuna richiesta da approvare" : "Richieste da approvare trovate");
        }

        public Task<ServiceResponse<TicketElencoDto>> Approva(int id, VersioneDto dto) =>
            Aggiorna(id, ticket => ticket.Approva(dto.RowVersion), "Richiesta approvata");

        public Task<ServiceResponse<TicketElencoDto>> Rifiuta(int id, RifiutaTicketDto dto) =>
            Aggiorna(id, ticket => ticket.Rifiuta(dto.Motivo, dto.RowVersion), "Richiesta rifiutata");

        public async Task<ServiceResponse<TicketElencoDto>> Annulla(ClaimsPrincipal chiamante, int id, VersioneDto dto)
        {
            var ticket = await _context.Tickets
                .VisibiliA(chiamante)
                .FirstOrDefaultAsync(t => t.Id == id);

            return ticket is null
                ? await NonDisponibile<TicketElencoDto>(id)
                : await Salva(ticket, ticket.Annulla(chiamante.EStaff(), dto.RowVersion), "Richiesta annullata");
        }

        public async Task<ServiceResponse<TicketElencoDto>> Chiudi(ClaimsPrincipal chiamante, int id, VersioneDto dto)
        {
            var ticket = await _context.Tickets
                .AsSplitQuery()
                .VisibiliA(chiamante)
                .Include(t => t.Operatori)
                .Include(t => t.Operazioni)
                .ThenInclude(o => o.MaterialiUtilizzati)
                .ThenInclude(m => m.Materiale)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket is null)
                return await NonDisponibile<TicketElencoDto>(id);

            if (!chiamante.EStaff() && !ticket.EResponsabile(chiamante.IdUtente()))
                return ServiceResponse<TicketElencoDto>.NonPermesso("Solo il tecnico responsabile o l'ufficio possono chiudere il ticket");

            return await Salva(ticket, ticket.Chiudi(dto.RowVersion), "Ticket chiuso", !chiamante.ETecnico());
        }

        public async Task<ServiceResponse<TicketElencoDto>> RegistraPagamento(int utenteId, int id, NuovoPagamentoDto dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

            if (ticket is null)
                return ServiceResponse<TicketElencoDto>.NonTrovato("Ticket non trovato");

            if (ticket.BloccoPagamento(dto.RowVersion) is { } blocco)
                return ServiceResponse<TicketElencoDto>.InConflitto(blocco);

            var errori = dto.Controlla(ticket.Residuo());

            if (errori.Count > 0)
                return ServiceResponse<TicketElencoDto>.NonValido(errori);

            ticket.RegistraPagamento(dto.NuovoPagamento(utenteId));

            return await Salva(ticket, null, "Pagamento registrato");
        }

        private async Task<ServiceResponse<TicketElencoDto>> Aggiorna(int id, Func<Ticket, string?> regola, string messaggio)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

            return ticket is null
                ? ServiceResponse<TicketElencoDto>.NonTrovato("Ticket non trovato")
                : await Salva(ticket, regola(ticket), messaggio);
        }

        private async Task<ServiceResponse<TicketElencoDto>> Salva(Ticket ticket, string? blocco, string messaggio, bool conPagamento = true)
        {
            if (blocco is not null)
                return ServiceResponse<TicketElencoDto>.InConflitto(blocco);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ServiceResponse<TicketElencoDto>.InConflitto(RegoleTicket.Modificato);
            }

            return await Riga(ticket, messaggio, conPagamento);
        }

        private async Task<ServiceResponse<T>> NonDisponibile<T>(int id) =>
            await _context.Tickets.AnyAsync(t => t.Id == id)
                ? ServiceResponse<T>.NonPermesso("Non hai accesso a questo ticket")
                : ServiceResponse<T>.NonTrovato("Ticket non trovato");

        private async Task<ServiceResponse<TicketElencoDto>> Riga(Ticket ticket, string messaggio, bool conPagamento = true) =>
            ServiceResponse<TicketElencoDto>.Riuscito(
                await _context.Tickets.Where(t => t.Id == ticket.Id).Select(TicketElencoDto.Da(conPagamento)).FirstAsync(),
                messaggio);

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
