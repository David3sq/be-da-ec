using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Mock.Data;
using Electro.Tests.Supporto;
using System.Net;
using Xunit;

namespace Electro.Tests
{
    public class FiltroTicketTests : IClassFixture<ApiElectro>
    {
        private readonly ApiElectro _api;
        private readonly MockDataStore _db = new();

        public FiltroTicketTests(ApiElectro api)
        {
            _api = api;
        }

        [Theory]
        [InlineData("tck-2026-0002", "0002")]
        [InlineData("GUASTO", "0003", "0005")]
        [InlineData("tetto", "0005", "0001")]
        [InlineData("tapparelle", "0003")]
        [InlineData("rossi", "0002", "0005", "0001")]
        [InlineData(" guasto  Mario ", "0005")]
        [InlineData("guasto bianchi rossi")]
        [InlineData("mario.rossi@example.com")]
        [InlineData("%")]
        public void LaRicercaGuardaQuelloCheSiVedeNellaRiga(string cerca, params string[] attesi) =>
            Assert.Equal(attesi, Trovati(new FiltroTicketDto { Cerca = cerca }));

        [Fact]
        public void SiFiltraPerClienteEPerTecnico()
        {
            Assert.Equal(["0003", "0004"], Trovati(new FiltroTicketDto { ProprietarioId = 6 }));
            Assert.Equal(["0002", "0001"], Trovati(new FiltroTicketDto { TecnicoId = 4 }));
            Assert.Equal(["0005"], Trovati(new FiltroTicketDto { ProprietarioId = 5, TecnicoId = 3, Cerca = "guasto" }));
        }

        [Fact]
        public void UnTicketPassaDaUnaSituazioneAllAltra()
        {
            var ticket = _db.Tickets.Single(t => t.Codice == "TCK-2026-0003");

            Assert.Empty(Situazioni(ticket));

            ticket.Approva(ticket.RowVersion);
            Assert.Equal([SituazioneTicket.DaAssegnare], Situazioni(ticket));

            ticket.Operatori.Add(new TicketOperatore { UtenteId = 3 });
            Assert.Empty(Situazioni(ticket));

            ticket.Operazioni.Add(new Operazione { DataCompletamento = DateTime.UtcNow, CostoManodopera = 50m });
            ticket.Chiudi(ticket.RowVersion);
            Assert.Equal([SituazioneTicket.DaConfermare], Situazioni(ticket));

            ticket.ConfermaImporto(null, null, ticket.RowVersion);
            Assert.Equal([SituazioneTicket.DaPagare], Situazioni(ticket));

            ticket.RegistraPagamento(new Pagamento { Importo = 20m });
            Assert.Equal([SituazioneTicket.DaPagare], Situazioni(ticket));

            ticket.RegistraPagamento(new Pagamento { Importo = 30m });
            Assert.Equal([SituazioneTicket.Pagato], Situazioni(ticket));
        }

        [Theory]
        [InlineData(Ruolo.Tech, SituazioneTicket.DaPagare, HttpStatusCode.Forbidden)]
        [InlineData(Ruolo.Tech, SituazioneTicket.Pagato, HttpStatusCode.Forbidden)]
        [InlineData(Ruolo.Tech, SituazioneTicket.DaConfermare, HttpStatusCode.OK)]
        [InlineData(Ruolo.User, SituazioneTicket.DaPagare, HttpStatusCode.OK)]
        [InlineData(Ruolo.Admin, SituazioneTicket.DaPagare, HttpStatusCode.OK)]
        public async Task ITecniciNonFiltranoPerPagamento(string ruolo, SituazioneTicket situazione, HttpStatusCode atteso)
        {
            using var risposta = await _api.Core.Chiama("GET", $"/api/ticket?situazione={situazione}", ApiDiProva.Token(3, ruolo));

            Assert.Equal(atteso, risposta.StatusCode);
        }

        private SituazioneTicket[] Situazioni(Ticket ticket) =>
            Enum.GetValues<SituazioneTicket>()
                .Where(s => Trovati(new FiltroTicketDto { Situazione = s }).Contains(ticket.Codice[^4..]))
                .ToArray();

        private string[] Trovati(FiltroTicketDto filtro) =>
            filtro.Applica(_db.Tickets.AsQueryable()).AsEnumerable().Select(t => t.Codice[^4..]).ToArray();
    }
}
