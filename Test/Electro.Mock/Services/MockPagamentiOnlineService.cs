using Electro.Domain.Dto;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockPagamentiOnlineService : IPagamentiOnlineService
    {
        public const string Pagina = "/pagamento-di-prova";

        private readonly MockDataStore _db;
        private readonly IHttpContextAccessor _http;

        public MockPagamentiOnlineService(MockDataStore db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        public Task<ServiceResponse<PagamentoOnlineDto>> Avvia(ClaimsPrincipal chiamante, int ticketId)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                {
                    return Task.FromResult(_db.Tickets.Any(t => t.Id == ticketId)
                        ? ServiceResponse<PagamentoOnlineDto>.NonPermesso("Non hai accesso a questo ticket")
                        : ServiceResponse<PagamentoOnlineDto>.NonTrovato("Ticket non trovato"));
                }

                if (ticket.BloccoPagamentoOnline() is { } blocco)
                    return Task.FromResult(ServiceResponse<PagamentoOnlineDto>.InConflitto(blocco));

                var richiesta = _http.HttpContext!.Request;

                return Task.FromResult(ServiceResponse<PagamentoOnlineDto>.Riuscito(
                    new PagamentoOnlineDto
                    {
                        Url = new Uri(new Uri($"{richiesta.Scheme}://{richiesta.Host}"), $"{Pagina}/{ticket.Id}").ToString(),
                        Importo = ticket.Residuo(),
                        Scadenza = DateTime.UtcNow.AddHours(12)
                    },
                    "Pagamento avviato"));
            }
        }

        public Task<ServiceResponse<string>> Conferma(string corpo, string? firma) =>
            Task.FromResult(ServiceResponse<string>.NonAttivo("In modalità mock il pagamento si conferma aprendo la pagina di prova."));

        public static string Paga(MockDataStore db, int ticketId)
        {
            lock (db.Sync)
            {
                var ticket = db.Tickets.FirstOrDefault(t => t.Id == ticketId);

                if (ticket is null)
                    return "Ticket non trovato";

                if (ticket.BloccoPagamentoOnline() is { } blocco)
                    return blocco;

                var conferma = new ConfermaPagamento($"prova-{Guid.NewGuid():N}", ticket.Id, ticket.Residuo(), DateTimeOffset.UtcNow);
                var pagamento = conferma.NuovoPagamento();
                pagamento.Id = db.Pagamenti.Count == 0 ? 1 : db.Pagamenti.Max(p => p.Id) + 1;
                pagamento.TicketId = ticket.Id;
                pagamento.Ticket = ticket;

                db.Pagamenti.Add(pagamento);
                ticket.RegistraPagamento(pagamento);
                ticket.RowVersion = db.NuovaVersione();

                return $"Pagamento di prova registrato per il ticket {ticket.Codice}: puoi tornare all'app.";
            }
        }
    }
}
