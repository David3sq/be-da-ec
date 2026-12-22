using Electro.Domain.Models;
using Electro.Tests.Supporto;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace Electro.Tests
{
    public class PermessiTests : IClassFixture<ApiElectro>
    {
        private const int IdOwner = 1;
        private const int IdAdmin = 2;
        private const int IdTecnico = 3;
        private const int IdCliente = 5;

        private static readonly Dictionary<string, int> UtentePerRuolo = new()
        {
            [Ruolo.Owner] = IdOwner,
            [Ruolo.Admin] = IdAdmin,
            [Ruolo.Tech] = IdTecnico,
            [Ruolo.User] = IdCliente
        };

        private static readonly string[] SoloOwner = [Ruolo.Owner];
        private static readonly string[] SoloCliente = [Ruolo.User];
        private static readonly string[] Ufficio = [Ruolo.Owner, Ruolo.Admin];
        private static readonly string[] Staff = [Ruolo.Owner, Ruolo.Admin, Ruolo.Tech];
        private static readonly string[] UfficioECliente = [Ruolo.Owner, Ruolo.Admin, Ruolo.User];
        private static readonly string[] Tutti = [Ruolo.Owner, Ruolo.Admin, Ruolo.Tech, Ruolo.User];

        private static readonly string[] RottePubbliche =
        [
            "POST /api/auth/register",
            "POST /api/auth/login",
            "POST /api/pagamenti/webhook"
        ];

        private static readonly Dictionary<string, string[]> PermessiAuth = new()
        {
            ["PUT /api/auth/password"] = Tutti,
            ["GET /api/utenti"] = Ufficio,
            ["GET /api/utenti/{id}"] = Ufficio,
            ["DELETE /api/utenti/{id}"] = SoloOwner,
            ["PUT /api/utenti/{id}/ruolo"] = SoloOwner,
            ["POST /api/utenti/{id}/abilita"] = SoloOwner,
            ["POST /api/utenti/{id}/disabilita"] = SoloOwner
        };

        private static readonly Dictionary<string, string[]> PermessiCore = new()
        {
            ["GET /api/profilo"] = Tutti,
            ["PUT /api/profilo"] = Tutti,
            ["GET /api/profilo/fatturazione"] = SoloCliente,
            ["PUT /api/profilo/fatturazione"] = SoloCliente,
            ["GET /api/utenti/{id}/fatturazione"] = Ufficio,
            ["GET /api/impianti"] = Tutti,
            ["GET /api/impianti/{id}"] = Tutti,
            ["POST /api/impianti"] = Ufficio,
            ["PUT /api/impianti/{id}"] = Ufficio,
            ["POST /api/impianti/{id}/dismetti"] = Ufficio,
            ["GET /api/tipi-impianto"] = Tutti,
            ["POST /api/tipi-impianto"] = Ufficio,
            ["PUT /api/tipi-impianto/{id}"] = Ufficio,
            ["GET /api/tipologie-ticket"] = Tutti,
            ["POST /api/tipologie-ticket"] = Ufficio,
            ["PUT /api/tipologie-ticket/{id}"] = Ufficio,
            ["GET /api/materiali"] = Staff,
            ["POST /api/materiali"] = Ufficio,
            ["PUT /api/materiali/{id}"] = Ufficio,
            ["GET /api/ticket"] = Tutti,
            ["POST /api/ticket"] = UfficioECliente,
            ["GET /api/ticket/da-approvare"] = Ufficio,
            ["GET /api/ticket/{id}"] = Tutti,
            ["GET /api/ticket/{id}/costi"] = Tutti,
            ["GET /api/ticket/{id}/bonifico"] = UfficioECliente,
            ["POST /api/ticket/{id}/approva"] = Ufficio,
            ["POST /api/ticket/{id}/rifiuta"] = Ufficio,
            ["POST /api/ticket/{id}/annulla"] = UfficioECliente,
            ["POST /api/ticket/{id}/chiudi"] = Staff,
            ["POST /api/ticket/{id}/conferma-importo"] = Ufficio,
            ["POST /api/ticket/{id}/pagamenti"] = Ufficio,
            ["POST /api/ticket/{id}/pagamento-online"] = SoloCliente,
            ["POST /api/ticket/{id}/operatori"] = Ufficio,
            ["DELETE /api/ticket/{id}/operatori/{utenteId}"] = Ufficio,
            ["PUT /api/ticket/{id}/responsabile"] = Ufficio,
            ["POST /api/ticket/{ticketId}/operazioni"] = Staff,
            ["PUT /api/operazioni/{id}"] = Staff,
            ["POST /api/operazioni/{id}/completa"] = Staff,
            ["GET /api/operazioni/{id}/materiali"] = Staff,
            ["POST /api/operazioni/{id}/materiali"] = Staff,
            ["DELETE /api/operazioni/{id}/materiali/{rigaId}"] = Staff
        };

        private readonly ApiElectro _api;

        public PermessiTests(ApiElectro api)
        {
            _api = api;
        }

        public static TheoryData<string> RotteAuth => Elenco(PermessiAuth);

        public static TheoryData<string> RotteCore => Elenco(PermessiCore);

        [Fact]
        public void OgniRottaHaIPermessiDichiarati()
        {
            var dichiarate = PermessiAuth.Keys.Concat(PermessiCore.Keys).Concat(RottePubbliche);
            var esistenti = Rotte.Di(ApiElectro.ProgrammaAuth).Concat(Rotte.Di(ApiElectro.ProgrammaCore));

            Assert.Equal(dichiarate.Order(StringComparer.Ordinal), esistenti.Order(StringComparer.Ordinal));
        }

        [Theory]
        [MemberData(nameof(RotteAuth))]
        public Task PermessiDiAuth(string rotta) => Verifica(_api.Auth, rotta, PermessiAuth[rotta]);

        [Theory]
        [MemberData(nameof(RotteCore))]
        public Task PermessiDiCore(string rotta) => Verifica(_api.Core, rotta, PermessiCore[rotta]);

        [Fact]
        public async Task LeRottePubblicheNonChiedonoIlToken()
        {
            foreach (var rotta in RottePubbliche)
            {
                var api = rotta.Contains("/auth/") ? _api.Auth : _api.Core;

                Assert.True(await Ammesso(api, rotta, null), rotta);
            }
        }

        [Fact]
        public async Task UnTokenFirmatoConUnAltraChiaveNonVale()
        {
            var chiave = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
            using var risposta = await _api.Core.Chiama("GET", "/api/ticket", ApiDiProva.Token(IdOwner, Ruolo.Owner, chiave: chiave));

            Assert.Equal(HttpStatusCode.Unauthorized, risposta.StatusCode);
        }

        [Theory]
        [InlineData(IdAdmin, Ruolo.Admin, new[] { 1, 2, 3, 4, 5 })]
        [InlineData(IdTecnico, Ruolo.Tech, new[] { 1, 5 })]
        [InlineData(IdCliente, Ruolo.User, new[] { 1, 2, 5 })]
        public async Task OgnunoVedeSoloISuoiTicket(int id, string ruolo, int[] visibili)
        {
            var token = ApiDiProva.Token(id, ruolo);
            using var elenco = await _api.Core.Chiama("GET", "/api/ticket", token);
            var dati = await elenco.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(visibili, dati.GetProperty("data").GetProperty("elementi").EnumerateArray().Select(t => t.GetProperty("id").GetInt32()).Order());

            foreach (var ticket in Enumerable.Range(1, 5))
            {
                using var dettaglio = await _api.Core.Chiama("GET", $"/api/ticket/{ticket}", token);

                Assert.Equal(visibili.Contains(ticket) ? HttpStatusCode.OK : HttpStatusCode.Forbidden, dettaglio.StatusCode);
            }
        }

        private static async Task Verifica(ApiDiProva api, string rotta, string[] ruoliAttesi)
        {
            var ruoliAmmessi = new List<string>();

            foreach (var (ruolo, id) in UtentePerRuolo)
            {
                if (await Ammesso(api, rotta, ApiDiProva.Token(id, ruolo)))
                    ruoliAmmessi.Add(ruolo);

                Assert.False(await Ammesso(api, rotta, ApiDiProva.Token(id, ruolo, abilitato: false)), $"{ruolo} disabilitato");
            }

            Assert.Equal(ruoliAttesi, ruoliAmmessi);
            Assert.False(await Ammesso(api, rotta, null), "senza token");
        }

        private static async Task<bool> Ammesso(ApiDiProva api, string rotta, string? token)
        {
            var parti = rotta.Split(' ');
            using var risposta = await api.Chiama(parti[0], Rotte.ConIdInesistente(parti[1]), token);

            Assert.True(risposta.StatusCode < HttpStatusCode.InternalServerError || risposta.StatusCode == HttpStatusCode.ServiceUnavailable, $"{rotta}: {risposta.StatusCode}");

            return risposta.StatusCode is not (HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
        }

        private static TheoryData<string> Elenco(Dictionary<string, string[]> permessi)
        {
            var rotte = new TheoryData<string>();

            foreach (var rotta in permessi.Keys)
                rotte.Add(rotta);

            return rotte;
        }
    }
}
