using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class PagamentiOnlineService : IPagamentiOnlineService
    {
        private const int Tentativi = 10;
        private const int MillisecondiAttesa = 50;

        private readonly ElectroContext _context;
        private readonly IProviderPagamenti _provider;

        public PagamentiOnlineService(ElectroContext context, IProviderPagamenti provider)
        {
            _context = context;
            _provider = provider;
        }

        public async Task<ServiceResponse<PagamentoOnlineDto>> Avvia(ClaimsPrincipal chiamante, int ticketId)
        {
            var ticket = await _context.Tickets.AsNoTracking()
                .VisibiliA(chiamante)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket is null)
            {
                return await _context.Tickets.AnyAsync(t => t.Id == ticketId)
                    ? ServiceResponse<PagamentoOnlineDto>.NonPermesso("Non hai accesso a questo ticket")
                    : ServiceResponse<PagamentoOnlineDto>.NonTrovato("Ticket non trovato");
            }

            if (ticket.BloccoPagamentoOnline() is { } blocco)
                return ServiceResponse<PagamentoOnlineDto>.InConflitto(blocco);

            if (!_provider.Attivo)
                return ServiceResponse<PagamentoOnlineDto>.NonAttivo("Il pagamento online non è attivo: contatta l'ufficio.");

            return await _provider.CreaSessione(ticket, ticket.Residuo()) is { } sessione
                ? ServiceResponse<PagamentoOnlineDto>.Riuscito(sessione, "Pagamento avviato")
                : ServiceResponse<PagamentoOnlineDto>.NonAttivo("Il servizio di pagamento non risponde: riprova tra poco.");
        }

        public async Task<ServiceResponse<string>> Conferma(string corpo, string? firma)
        {
            if (!_provider.FirmaValida(corpo, firma))
                return ServiceResponse<string>.NonValido(new() { ["Firma"] = "La firma della conferma non è valida." });

            if (_provider.LeggiConferma(corpo) is not { } conferma)
                return ServiceResponse<string>.Riuscito(string.Empty, "Evento ignorato");

            for (var tentativo = 1; ; tentativo++)
            {
                if (await _context.Pagamenti.AnyAsync(p => p.Riferimento == conferma.Riferimento))
                    return ServiceResponse<string>.Riuscito(conferma.Riferimento, "Pagamento già registrato");

                var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == conferma.TicketId);

                if (ticket is null)
                    return ServiceResponse<string>.NonTrovato("Ticket non trovato");

                ticket.RegistraPagamento(conferma.NuovoPagamento());

                try
                {
                    await _context.SaveChangesAsync();
                    return ServiceResponse<string>.Riuscito(conferma.Riferimento, "Pagamento registrato");
                }
                catch (DbUpdateException ex) when ((ex is DbUpdateConcurrencyException || ex.ViolaUnicita()) && tentativo < Tentativi)
                {
                    _context.ChangeTracker.Clear();
                    await Task.Delay(Random.Shared.Next(MillisecondiAttesa));
                }
            }
        }
    }
}
