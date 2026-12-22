using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Mock.Data;
using Xunit;

namespace Electro.Tests
{
    public class StatiTicketTests
    {
        private const string Approva = "approva";
        private const string Rifiuta = "rifiuta";
        private const string AnnullaCliente = "annulla dal cliente";
        private const string AnnullaUfficio = "annulla dall'ufficio";
        private const string Chiudi = "chiudi";

        private static readonly Dictionary<string, Func<Ticket, byte[], string?>> Azioni = new()
        {
            [Approva] = (ticket, versione) => ticket.Approva(versione),
            [Rifiuta] = (ticket, versione) => ticket.Rifiuta("Fuori zona", versione),
            [AnnullaCliente] = (ticket, versione) => ticket.Annulla(daUfficio: false, versione),
            [AnnullaUfficio] = (ticket, versione) => ticket.Annulla(daUfficio: true, versione),
            [Chiudi] = (ticket, versione) => ticket.Chiudi(versione)
        };

        private readonly MockDataStore _db = new();

        [Theory]
        [InlineData(Approva, StatoTicket.Pending, StatoTicket.InEvasione)]
        [InlineData(Rifiuta, StatoTicket.Pending, StatoTicket.Annullato)]
        [InlineData(AnnullaCliente, StatoTicket.Pending, StatoTicket.Annullato)]
        [InlineData(AnnullaUfficio, StatoTicket.Pending, StatoTicket.Annullato)]
        [InlineData(AnnullaUfficio, StatoTicket.InEvasione, StatoTicket.Annullato)]
        [InlineData(Chiudi, StatoTicket.InEvasione, StatoTicket.Completo)]
        public void PassaggiAmmessi(string azione, StatoTicket da, StatoTicket a)
        {
            var ticket = TicketPronto(da);

            Assert.Null(Azioni[azione](ticket, ticket.RowVersion));
            Assert.Equal(a, ticket.Stato);
            Assert.Equal(a is StatoTicket.Completo or StatoTicket.Annullato, ticket.DataChiusura is not null);
        }

        [Theory]
        [InlineData(Approva, StatoTicket.InEvasione)]
        [InlineData(Approva, StatoTicket.Completo)]
        [InlineData(Approva, StatoTicket.Annullato)]
        [InlineData(Rifiuta, StatoTicket.InEvasione)]
        [InlineData(Rifiuta, StatoTicket.Completo)]
        [InlineData(Rifiuta, StatoTicket.Annullato)]
        [InlineData(AnnullaCliente, StatoTicket.InEvasione)]
        [InlineData(AnnullaCliente, StatoTicket.Completo)]
        [InlineData(AnnullaCliente, StatoTicket.Annullato)]
        [InlineData(AnnullaUfficio, StatoTicket.Completo)]
        [InlineData(AnnullaUfficio, StatoTicket.Annullato)]
        [InlineData(Chiudi, StatoTicket.Pending)]
        [InlineData(Chiudi, StatoTicket.Completo)]
        [InlineData(Chiudi, StatoTicket.Annullato)]
        public void PassaggiVietati(string azione, StatoTicket da) =>
            Rifiutato(TicketPronto(da), ticket => Azioni[azione](ticket, ticket.RowVersion));

        [Theory]
        [InlineData(Approva, StatoTicket.Pending)]
        [InlineData(Rifiuta, StatoTicket.Pending)]
        [InlineData(AnnullaCliente, StatoTicket.Pending)]
        [InlineData(AnnullaUfficio, StatoTicket.InEvasione)]
        [InlineData(Chiudi, StatoTicket.InEvasione)]
        public void UnaVersioneVecchiaNonPassa(string azione, StatoTicket da) =>
            Assert.Equal(RegoleTicket.Modificato, Rifiutato(TicketPronto(da), ticket => Azioni[azione](ticket, [])));

        [Fact]
        public void NonSiChiudeConUnOperazioneAperta() =>
            Rifiutato(Ticket(StatoTicket.InEvasione), ticket => ticket.Chiudi(ticket.RowVersion));

        [Fact]
        public void NonSiChiudeSenzaOperazioni()
        {
            var richiesta = Ticket(StatoTicket.Pending);
            Assert.Null(richiesta.Approva(richiesta.RowVersion));

            Rifiutato(richiesta, ticket => ticket.Chiudi(ticket.RowVersion));
        }

        [Fact]
        public void DopoLaChiusuraNonSiModificaNulla()
        {
            var ticket = TicketPronto(StatoTicket.InEvasione);
            Assert.Null(ticket.Chiudi(ticket.RowVersion));

            Assert.NotNull(ticket.BloccoLavorazione());
            Assert.All(ticket.Operazioni, o => Assert.NotNull(o.BloccoModifica()));
            Assert.NotNull(ticket.Rimuovi(ticket.Operatori.First()));
        }

        [Theory]
        [InlineData(StatoTicket.Pending)]
        [InlineData(StatoTicket.InEvasione)]
        [InlineData(StatoTicket.Annullato)]
        public void SiConfermaESiPagaSoloUnTicketChiuso(StatoTicket stato)
        {
            var ticket = Ticket(stato);

            Assert.NotNull(ticket.ConfermaImporto(null, null, ticket.RowVersion));
            Assert.NotNull(ticket.BloccoPagamento(ticket.RowVersion));
            Assert.NotNull(ticket.BloccoPagamentoOnline());
        }

        [Fact]
        public void LaPrimaOperazioneCompletataAttivaLImpianto()
        {
            var ticket = Ticket(StatoTicket.InEvasione);
            ticket.Impianto.Stato = StatoImpianto.Bozza;

            Assert.Null(ticket.Operazioni.First().Completa(10));
            Assert.Equal(StatoImpianto.Attivo, ticket.Impianto.Stato);
        }

        [Theory]
        [InlineData(StatoTicket.Pending, false)]
        [InlineData(StatoTicket.InEvasione, false)]
        [InlineData(StatoTicket.Completo, true)]
        public void UnImpiantoSiDismetteSoloSenzaRichiesteAperte(StatoTicket stato, bool ammesso)
        {
            var impianto = Ticket(stato).Impianto;

            Assert.Equal(ammesso, impianto.Dismetti(impianto.RowVersion) is null);
            Assert.Equal(ammesso, impianto.Stato == StatoImpianto.Dismesso);
        }

        private static string Rifiutato(Ticket ticket, Func<Ticket, string?> azione)
        {
            var prima = (ticket.Stato, ticket.DataChiusura, ticket.ImportoTotale, ticket.StatoPagamento, ticket.MotivoRifiuto);
            var motivo = azione(ticket);

            Assert.NotNull(motivo);
            Assert.Equal(prima, (ticket.Stato, ticket.DataChiusura, ticket.ImportoTotale, ticket.StatoPagamento, ticket.MotivoRifiuto));

            return motivo;
        }

        private Ticket Ticket(StatoTicket stato) => _db.Tickets.First(t => t.Stato == stato);

        private Ticket TicketPronto(StatoTicket stato)
        {
            var ticket = Ticket(stato);

            foreach (var operazione in ticket.Operazioni)
                operazione.DataCompletamento ??= DateTime.UtcNow;

            return ticket;
        }
    }
}
