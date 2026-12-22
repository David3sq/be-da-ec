using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Mock.Data;
using Xunit;

namespace Electro.Tests
{
    public class PrezzoTests
    {
        private readonly MockDataStore _db = new();

        [Theory]
        [InlineData("TCK-2025-0001", 3202.00, 1350.00, 4552.00)]
        [InlineData("TCK-2026-0002", 0.00, 0.00, 0.00)]
        [InlineData("TCK-2026-0003", 0.00, 0.00, 0.00)]
        [InlineData("TCK-2026-0005", 12.40, 120.00, 132.40)]
        public void PrezzoDeiTicketMock(string codice, decimal materiali, decimal manodopera, decimal intervento)
        {
            var costi = CostiTicketDto.Da(Ticket(codice));

            Assert.Equal((materiali, manodopera, intervento), (costi.TotaleMateriali, costi.TotaleManodopera, costi.TotaleIntervento));
        }

        [Fact]
        public void OgniRigaValeQuantitaPerPrezzoStorico()
        {
            var righe = CostiTicketDto.Da(Ticket("TCK-2025-0001")).Materiali;

            Assert.Equal([1980.00m, 72.00m, 1150.00m], righe.Select(r => r.Subtotale));
            Assert.All(righe, r => Assert.Equal(r.Quantita * r.PrezzoUnitario, r.Subtotale));
        }

        [Fact]
        public void IlPrezzoDiListinoNonCambiaGliInterventiFatti()
        {
            foreach (var materiale in _db.Materiali)
                materiale.PrezzoUnitario *= 10;

            Assert.Equal(4552.00m, CostiTicketDto.Da(Ticket("TCK-2025-0001")).TotaleIntervento);
        }

        [Fact]
        public void LArrotondamentoSiFaSuOgniRiga()
        {
            var costi = CostiTicketDto.Da(TicketConMateriali((0.333m, 1.00m), (0.333m, 1.00m), (0.5m, 0.01m)));

            Assert.Equal([0.33m, 0.33m, 0.01m], costi.Materiali.Select(r => r.Subtotale));
            Assert.Equal(0.67m, costi.TotaleMateriali);
        }

        [Fact]
        public void AllaChiusuraIlTotaleVieneSalvatoMaNonConfermato()
        {
            var ticket = TicketChiuso((2m, 10.25m));

            Assert.Equal((20.50m, null, 0m), (ticket.ImportoTotale, ticket.DataConfermaImporto, ticket.Residuo()));
            Assert.Equal(CostiTicketDto.Da(ticket).TotaleIntervento, ticket.ImportoTotale);
        }

        [Fact]
        public void LUfficioConfermaIlTotaleCalcolato()
        {
            var ticket = TicketChiuso((2m, 10.25m));

            Assert.Null(ticket.ConfermaImporto(null, null, ticket.RowVersion));
            Assert.NotNull(ticket.DataConfermaImporto);
            Assert.Equal((20.50m, 20.50m, StatoPagamento.NonPagato), (ticket.ImportoTotale, ticket.Residuo(), ticket.StatoPagamento));
        }

        [Fact]
        public void LImportoSiCorreggeFinoAlPrimoPagamento()
        {
            var ticket = TicketChiuso((2m, 10.25m));

            Assert.Null(ticket.ConfermaImporto(30m, "IVA inclusa", ticket.RowVersion));
            Assert.Null(ticket.ConfermaImporto(25m, null, ticket.RowVersion));
            Assert.Equal((25m, 25m), (ticket.ImportoTotale, ticket.Residuo()));

            ticket.RegistraPagamento(new Pagamento { Importo = 10m });

            Assert.NotNull(ticket.ConfermaImporto(20m, null, ticket.RowVersion));
            Assert.Equal((25m, 15m), (ticket.ImportoTotale, ticket.Residuo()));
        }

        [Fact]
        public void SenzaConfermaNonSiPaga()
        {
            var ticket = TicketChiuso((2m, 10.25m));

            Assert.NotNull(ticket.BloccoPagamento(ticket.RowVersion));
            Assert.NotNull(ticket.BloccoPagamentoOnline());

            Assert.Null(ticket.ConfermaImporto(null, null, ticket.RowVersion));
            Assert.Null(ticket.BloccoPagamento(ticket.RowVersion));
            Assert.Null(ticket.BloccoPagamentoOnline());
        }

        [Fact]
        public void IlClienteVedeIPrezziSoloDopoLaConferma()
        {
            var ticket = Ticket("TCK-2026-0005");
            ticket.DataConfermaImporto = null;

            var prima = TicketDto.Da(ticket, VistaTicket.Cliente);

            Assert.Null(prima.ImportoTotale);
            Assert.Null(prima.Costi);
            Assert.Null(prima.Pagamento);
            Assert.Null(TicketElencoDto.Da(VistaTicket.Cliente).Compile()(ticket).ImportoTotale);
            Assert.All(prima.Operazioni, o => Assert.Null(o.CostoManodopera));
            Assert.All(prima.Operazioni.SelectMany(o => o.Materiali), m => Assert.Null(m.PrezzoUnitarioStorico));
            Assert.Equal(132.40m, TicketDto.Da(ticket, VistaTicket.Ufficio).Costi?.TotaleIntervento);

            ticket.DataConfermaImporto = DateTime.UtcNow;

            var dopo = TicketDto.Da(ticket, VistaTicket.Cliente);

            Assert.Equal((132.40m, 132.40m, 32.40m), (dopo.ImportoTotale, dopo.Costi?.ImportoConfermato, dopo.Pagamento?.Residuo));
            Assert.Equal(120.00m, dopo.Operazioni.Single().CostoManodopera);
        }

        [Fact]
        public void UnInterventoGratuitoRisultaPagato()
        {
            var ticket = TicketChiuso();

            Assert.Null(ticket.ConfermaImporto(null, null, ticket.RowVersion));
            Assert.Equal((0m, StatoPagamento.Pagato), (ticket.ImportoTotale, ticket.StatoPagamento));
        }

        [Theory]
        [InlineData(4552.00, 4552.00, StatoPagamento.Pagato, 0.00)]
        [InlineData(132.40, 100.00, StatoPagamento.PagatoParziale, 32.40)]
        [InlineData(132.40, 150.00, StatoPagamento.Pagato, 0.00)]
        [InlineData(132.40, 0.00, StatoPagamento.NonPagato, 132.40)]
        [InlineData(132.40, 0.00, StatoPagamento.Rimborsato, 0.00)]
        public void IlResiduoNonEMaiNegativo(decimal totale, decimal pagato, StatoPagamento stato, decimal residuo)
        {
            var ticket = new Ticket { ImportoTotale = totale, ImportoPagato = pagato, StatoPagamento = stato, DataConfermaImporto = DateTime.UtcNow };

            Assert.Equal(residuo, ticket.Residuo());
        }

        [Fact]
        public void IPagamentiAggiornanoLoStatoDaSoli()
        {
            var ticket = Ticket("TCK-2026-0005");

            ticket.RegistraPagamento(new Pagamento { Importo = 32.39m });
            Assert.Equal((0.01m, StatoPagamento.PagatoParziale), (ticket.Residuo(), ticket.StatoPagamento));

            ticket.RegistraPagamento(new Pagamento { Importo = 0.01m });
            Assert.Equal((0m, StatoPagamento.Pagato), (ticket.Residuo(), ticket.StatoPagamento));
            Assert.Equal(ticket.ImportoPagato, ticket.Pagamenti.Sum(p => p.Importo));
        }

        [Theory]
        [InlineData(32.40, true)]
        [InlineData(32.41, false)]
        public void NonSiIncassaPiuDelResiduo(decimal importo, bool ammesso)
        {
            var errori = new NuovoPagamentoDto { Importo = importo }.Controlla(Ticket("TCK-2026-0005").Residuo());

            Assert.Equal(ammesso, errori.Count == 0);
        }

        private Ticket Ticket(string codice) => _db.Tickets.Single(t => t.Codice == codice);

        private static Ticket TicketChiuso(params (decimal Quantita, decimal Prezzo)[] righe)
        {
            var ticket = TicketConMateriali(righe);

            Assert.Null(ticket.Chiudi(ticket.RowVersion));

            return ticket;
        }

        private static Ticket TicketConMateriali(params (decimal Quantita, decimal Prezzo)[] righe) => new()
        {
            Stato = StatoTicket.InEvasione,
            RowVersion = [1],
            Operazioni =
            [
                new Operazione
                {
                    DataCompletamento = DateTime.UtcNow,
                    CostoManodopera = 0,
                    MaterialiUtilizzati = righe
                        .Select((r, i) => new MaterialeUtilizzato { Id = i, Quantita = r.Quantita, PrezzoUnitarioStorico = r.Prezzo, Materiale = new Materiale() })
                        .ToList()
                }
            ]
        };
    }
}
