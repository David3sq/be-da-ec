using Electro.Domain.Dto;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Mock.Data;
using Electro.Tests.Supporto;
using System.Net;
using Xunit;

namespace Electro.Tests
{
    public class BonificoTests : IClassFixture<ApiElectro>
    {
        private const string IbanDiEsempio = "IT60X0542811101000000123456";

        private readonly ApiElectro _api;

        public BonificoTests(ApiElectro api)
        {
            _api = api;
        }

        [Theory]
        [InlineData(5, HttpStatusCode.OK)]
        [InlineData(1, HttpStatusCode.Conflict)]
        [InlineData(2, HttpStatusCode.Conflict)]
        [InlineData(3, HttpStatusCode.Forbidden)]
        [InlineData(999, HttpStatusCode.NotFound)]
        public async Task IlClienteVedeLeCoordinateSoloSeDevePagare(int ticket, HttpStatusCode atteso)
        {
            using var risposta = await _api.Core.Chiama("GET", $"/api/ticket/{ticket}/bonifico", ApiDiProva.Token(5, Ruolo.User));

            Assert.Equal(atteso, risposta.StatusCode);
        }

        [Fact]
        public void ImportoECausaleArrivanoDalTicket()
        {
            var ticket = new MockDataStore().Tickets.Single(t => t.Codice == "TCK-2026-0005");
            var bonifico = BonificoDto.Da(ticket, new CoordinateBancarie("ASI", IbanDiEsempio));

            Assert.Equal(("ASI", IbanDiEsempio), (bonifico.Intestatario, bonifico.Iban));
            Assert.Equal((32.40m, "Intervento TCK-2026-0005"), (bonifico.Importo, bonifico.Causale));
        }

        [Fact]
        public void LeCoordinateArrivanoDallaConfigurazione()
        {
            Assert.False(CoordinateBancarie.Da(null, " ").Presenti);
            Assert.Equal(new CoordinateBancarie("ASI", IbanDiEsempio), CoordinateBancarie.Da(" ASI ", "it60 x054 2811 1010 0000 0123 456"));
        }

        [Theory]
        [InlineData("DE89 3704 0044 0532 0130 00")]
        [InlineData("GB82 WEST 1234 5698 7654 32")]
        [InlineData("FR14 2004 1010 0505 0001 3M02 606")]
        public void VannoBeneAncheGliIbanEsteri(string iban) =>
            Assert.Equal(iban.Replace(" ", ""), CoordinateBancarie.Da("ASI", iban).Iban);

        [Theory]
        [InlineData("ASI", "IT60X0542811101000000123457")]
        [InlineData("ASI", "IT60X054281110100000012345")]
        [InlineData("ASI", "IT60X05428111010000001234567")]
        [InlineData("ASI", "IT60X0542811101000000123456;")]
        [InlineData("ASI", "DE89370400440532013001")]
        [InlineData("ASI", "IT60")]
        [InlineData("ASI", null)]
        [InlineData(null, IbanDiEsempio)]
        public void CoordinateSbagliateFermanoLAvvio(string? intestatario, string? iban) =>
            Assert.Throws<InvalidOperationException>(() => CoordinateBancarie.Da(intestatario, iban));
    }
}
