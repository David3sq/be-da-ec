using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Electro.Core.Services
{
    public class StripePagamenti : IProviderPagamenti
    {
        private const string IndirizzoStripe = "https://api.stripe.com";
        private const int SecondiFinestra = 12 * 60 * 60;
        private const int SecondiMargine = 35 * 60;
        private const int SecondiTolleranza = 300;
        private const int Tentativi = 3;

        private static readonly JsonSerializerOptions Formato = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        private readonly HttpClient _http;
        private readonly ILogger<StripePagamenti> _logger;
        private readonly string? _chiaveSegreta;
        private readonly string? _segretoWebhook;
        private readonly string? _urlRitorno;

        public StripePagamenti(HttpClient http, IConfiguration configuration, ILogger<StripePagamenti> logger)
        {
            _http = http;
            _http.BaseAddress = new Uri(configuration["Stripe:Indirizzo"] ?? IndirizzoStripe);
            _http.Timeout = TimeSpan.FromSeconds(15);
            _logger = logger;
            _chiaveSegreta = configuration["Stripe:ChiaveSegreta"].ValoreONull();
            _segretoWebhook = configuration["Stripe:SegretoWebhook"].ValoreONull();
            _urlRitorno = configuration["Stripe:UrlRitorno"].ValoreONull();
        }

        public bool Attivo => _chiaveSegreta is not null && _segretoWebhook is not null && _urlRitorno is not null;

        public async Task<PagamentoOnlineDto?> CreaSessione(Ticket ticket, decimal importo)
        {
            var finestra = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / SecondiFinestra;
            var scadenza = (finestra + 1) * SecondiFinestra + SecondiMargine;
            var campi = Campi(ticket, importo, scadenza);

            for (var tentativo = 1; tentativo <= Tentativi; tentativo++)
            {
                var chiave = $"ticket-{ticket.Id}-{Convert.ToHexString(ticket.RowVersion)}-{finestra}-{tentativo}";

                try
                {
                    using var risposta = await _http.SendAsync(Richiesta(campi, chiave));

                    if (risposta.IsSuccessStatusCode && await risposta.Content.ReadFromJsonAsync<Sessione>(Formato) is { Url: { } url })
                    {
                        return new PagamentoOnlineDto
                        {
                            Url = url,
                            Importo = importo,
                            Scadenza = DateTimeOffset.FromUnixTimeSeconds(scadenza).UtcDateTime
                        };
                    }

                    _logger.LogError("Stripe ha risposto {Stato} alla richiesta di pagamento del ticket {TicketId}", (int)risposta.StatusCode, ticket.Id);

                    if ((int)risposta.StatusCode < 500)
                        return null;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
                {
                    _logger.LogError(ex, "Stripe non risponde alla richiesta di pagamento del ticket {TicketId}", ticket.Id);
                    return null;
                }
            }

            return null;
        }

        public bool FirmaValida(string corpo, string? firma)
        {
            if (_segretoWebhook is null || firma is null)
                return false;

            var parti = firma.Split(',')
                .Select(p => p.Trim().Split('=', 2))
                .Where(p => p.Length == 2)
                .ToLookup(p => p[0], p => p[1]);
            var istante = parti["t"].FirstOrDefault();

            if (!long.TryParse(istante, NumberStyles.None, CultureInfo.InvariantCulture, out var secondi)
                || Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - secondi) > SecondiTolleranza)
                return false;

            var attesa = Convert.ToHexStringLower(HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(_segretoWebhook),
                Encoding.UTF8.GetBytes($"{istante}.{corpo}")));

            return parti["v1"].Any(v => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(v), Encoding.UTF8.GetBytes(attesa)));
        }

        public ConfermaPagamento? LeggiConferma(string corpo)
        {
            var evento = JsonSerializer.Deserialize<Evento>(corpo, Formato);

            if (evento is not { Type: "checkout.session.completed" or "checkout.session.async_payment_succeeded", Data.Object: { } sessione })
                return null;

            if (sessione is not { PaymentStatus: "paid", Id: { } id, AmountTotal: { } centesimi, Metadata: { } dati }
                || !int.TryParse(dati.GetValueOrDefault("ticketId"), out var ticketId))
                return null;

            return new ConfermaPagamento(id, ticketId, centesimi / 100m, DateTimeOffset.FromUnixTimeSeconds(evento.Created));
        }

        private Dictionary<string, string> Campi(Ticket ticket, decimal importo, long scadenza) => new()
        {
            ["mode"] = "payment",
            ["locale"] = "it",
            ["line_items[0][quantity]"] = "1",
            ["line_items[0][price_data][currency]"] = "eur",
            ["line_items[0][price_data][unit_amount]"] = decimal.ToInt64(importo * 100).ToString(CultureInfo.InvariantCulture),
            ["line_items[0][price_data][product_data][name]"] = $"Intervento {ticket.Codice}",
            ["client_reference_id"] = ticket.Codice,
            ["metadata[ticketId]"] = ticket.Id.ToString(CultureInfo.InvariantCulture),
            ["expires_at"] = scadenza.ToString(CultureInfo.InvariantCulture),
            ["success_url"] = _urlRitorno!,
            ["cancel_url"] = _urlRitorno!
        };

        private HttpRequestMessage Richiesta(Dictionary<string, string> campi, string chiave)
        {
            var richiesta = new HttpRequestMessage(HttpMethod.Post, "v1/checkout/sessions") { Content = new FormUrlEncodedContent(campi) };
            richiesta.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _chiaveSegreta);
            richiesta.Headers.Add("Idempotency-Key", chiave);

            return richiesta;
        }

        private record Evento(string? Type, long Created, DatiEvento? Data);

        private record DatiEvento(Sessione? Object);

        private record Sessione(string? Id, string? Url, string? PaymentStatus, long? AmountTotal, Dictionary<string, string>? Metadata);
    }
}
