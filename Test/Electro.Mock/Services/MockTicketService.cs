using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Models;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Electro.Mock.Data;
using System.Security.Claims;

namespace Electro.Mock.Services
{
    public class MockTicketService : ITicketService
    {
        private readonly MockDataStore _db;

        public MockTicketService(MockDataStore db)
        {
            _db = db;
        }

        public Task<ServiceResponse<PaginaDto<TicketElencoDto>>> GetElenco(ClaimsPrincipal chiamante, FiltroTicketDto filtro)
        {
            var vista = chiamante.Vista();

            if (filtro.ChiedePagamenti() && !vista.Pagamenti)
                return Task.FromResult(ServiceResponse<PaginaDto<TicketElencoDto>>.NonPermesso(FiltroTicketDto.PagamentiRiservati));

            lock (_db.Sync)
            {
                var query = filtro.Applica(_db.Tickets.AsQueryable().VisibiliA(chiamante));
                var pagina = filtro.Pagina ?? 1;
                var totale = query.Count();

                return Task.FromResult(new ServiceResponse<PaginaDto<TicketElencoDto>>
                {
                    Data = new PaginaDto<TicketElencoDto>
                    {
                        Elementi = query.Pagina(pagina).Select(TicketElencoDto.Da(vista)).ToList(),
                        Pagina = pagina,
                        Totale = totale
                    },
                    Message = totale == 0 ? "Nessun ticket trovato" : "Ticket trovati"
                });
            }
        }

        public Task<ServiceResponse<TicketDto>> GetDettaglio(ClaimsPrincipal chiamante, int id)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == id);

                return Task.FromResult(ticket is null
                    ? NonDisponibile<TicketDto>(id)
                    : ServiceResponse<TicketDto>.Riuscito(
                        TicketDto.Da(ticket, chiamante.Vista()),
                        "Ticket trovato"));
            }
        }

        public Task<ServiceResponse<CostiTicketDto>> GetCosti(ClaimsPrincipal chiamante, int id)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == id);

                if (ticket is null)
                    return Task.FromResult(NonDisponibile<CostiTicketDto>(id));

                return Task.FromResult(ticket.PrezziVisibili(chiamante.Vista())
                    ? ServiceResponse<CostiTicketDto>.Riuscito(CostiTicketDto.Da(ticket), "Costi calcolati")
                    : ServiceResponse<CostiTicketDto>.NonPermesso(RegoleTicket.PrezzoDaConfermare));
            }
        }

        public Task<ServiceResponse<BonificoDto>> GetBonifico(ClaimsPrincipal chiamante, int id)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == id);

                if (ticket is null)
                    return Task.FromResult(NonDisponibile<BonificoDto>(id));

                return Task.FromResult(ticket.BloccoSaldo() is { } blocco
                    ? ServiceResponse<BonificoDto>.InConflitto(blocco)
                    : ServiceResponse<BonificoDto>.Riuscito(BonificoDto.Da(ticket, MockSeed.Coordinate), "Coordinate per il bonifico"));
            }
        }

        public Task<ServiceResponse<TicketElencoDto>> Apri(ClaimsPrincipal chiamante, NuovoTicketDto dto)
        {
            lock (_db.Sync)
            {
                var impianto = _db.Impianti.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(i => i.Id == dto.ImpiantoId);
                var tipologia = _db.TicketAnagrafiche.FirstOrDefault(t => t.Id == dto.TipologiaId);

                var errori = dto.Controlla(impianto, tipologia);

                if (errori.Count > 0)
                    return Task.FromResult(ServiceResponse<TicketElencoDto>.NonValido(errori));

                var ticket = new Ticket { UtenteCreatoreId = chiamante.IdUtente() };
                dto.ApplicaA(ticket);
                SalvaConCodice(ticket);
                Collega(ticket);

                return Task.FromResult(Riga(ticket, "Richiesta aperta", chiamante.Vista()));
            }
        }

        public Task<ServiceResponse<List<TicketElencoDto>>> GetDaApprovare()
        {
            lock (_db.Sync)
            {
                var richieste = _db.Tickets.AsQueryable()
                    .Where(t => t.Stato == StatoTicket.Pending)
                    .OrderBy(t => t.DataCreazione)
                    .ThenBy(t => t.Id)
                    .Select(TicketElencoDto.Da(VistaTicket.Ufficio))
                    .ToList();

                return Task.FromResult(ServiceResponse<List<TicketElencoDto>>.Riuscito(
                    richieste,
                    richieste.Count == 0 ? "Nessuna richiesta da approvare" : "Richieste da approvare trovate"));
            }
        }

        public Task<ServiceResponse<TicketElencoDto>> Approva(int id, VersioneDto dto) =>
            Aggiorna(id, ticket => ticket.Approva(dto.RowVersion), "Richiesta approvata");

        public Task<ServiceResponse<TicketElencoDto>> Rifiuta(int id, RifiutaTicketDto dto) =>
            Aggiorna(id, ticket => ticket.Rifiuta(dto.Motivo, dto.RowVersion), "Richiesta rifiutata");

        public Task<ServiceResponse<TicketElencoDto>> Annulla(ClaimsPrincipal chiamante, int id, VersioneDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == id);

                return Task.FromResult(ticket is null
                    ? NonDisponibile<TicketElencoDto>(id)
                    : Salva(ticket, ticket.Annulla(chiamante.EStaff(), dto.RowVersion), "Richiesta annullata", chiamante.Vista()));
            }
        }

        public Task<ServiceResponse<TicketElencoDto>> Chiudi(ClaimsPrincipal chiamante, int id, VersioneDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.AsQueryable()
                    .VisibiliA(chiamante)
                    .FirstOrDefault(t => t.Id == id);

                if (ticket is null)
                    return Task.FromResult(NonDisponibile<TicketElencoDto>(id));

                if (!chiamante.EStaff() && !ticket.EResponsabile(chiamante.IdUtente()))
                    return Task.FromResult(ServiceResponse<TicketElencoDto>.NonPermesso("Solo il tecnico responsabile o l'ufficio possono chiudere il ticket"));

                return Task.FromResult(Salva(ticket, ticket.Chiudi(dto.RowVersion), "Ticket chiuso", chiamante.Vista()));
            }
        }

        public Task<ServiceResponse<TicketElencoDto>> ConfermaImporto(int id, ConfermaImportoDto dto) =>
            Aggiorna(id, ticket => ticket.ConfermaImporto(dto.Importo, dto.Nota, dto.RowVersion), "Importo confermato");

        public Task<ServiceResponse<TicketElencoDto>> RegistraPagamento(int utenteId, int id, NuovoPagamentoDto dto)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);

                if (ticket is null)
                    return Task.FromResult(ServiceResponse<TicketElencoDto>.NonTrovato("Ticket non trovato"));

                if (ticket.BloccoPagamento(dto.RowVersion) is { } blocco)
                    return Task.FromResult(ServiceResponse<TicketElencoDto>.InConflitto(blocco));

                var errori = dto.Controlla(ticket.Residuo());

                if (errori.Count > 0)
                    return Task.FromResult(ServiceResponse<TicketElencoDto>.NonValido(errori));

                var pagamento = dto.NuovoPagamento(utenteId);
                Collega(pagamento, ticket);
                ticket.RegistraPagamento(pagamento);

                return Task.FromResult(Salva(ticket, null, "Pagamento registrato", VistaTicket.Ufficio));
            }
        }

        private Task<ServiceResponse<TicketElencoDto>> Aggiorna(int id, Func<Ticket, string?> regola, string messaggio)
        {
            lock (_db.Sync)
            {
                var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);

                return Task.FromResult(ticket is null
                    ? ServiceResponse<TicketElencoDto>.NonTrovato("Ticket non trovato")
                    : Salva(ticket, regola(ticket), messaggio, VistaTicket.Ufficio));
            }
        }

        private ServiceResponse<TicketElencoDto> Salva(Ticket ticket, string? blocco, string messaggio, VistaTicket vista)
        {
            if (blocco is not null)
                return ServiceResponse<TicketElencoDto>.InConflitto(blocco);

            ticket.RowVersion = _db.NuovaVersione();

            return Riga(ticket, messaggio, vista);
        }

        private ServiceResponse<T> NonDisponibile<T>(int id) =>
            _db.Tickets.Any(t => t.Id == id)
                ? ServiceResponse<T>.NonPermesso("Non hai accesso a questo ticket")
                : ServiceResponse<T>.NonTrovato("Ticket non trovato");

        private ServiceResponse<TicketElencoDto> Riga(Ticket ticket, string messaggio, VistaTicket vista) =>
            ServiceResponse<TicketElencoDto>.Riuscito(
                _db.Tickets.AsQueryable().Where(t => t.Id == ticket.Id).Select(TicketElencoDto.Da(vista)).First(),
                messaggio);

        private void Collega(Ticket ticket)
        {
            ticket.Impianto = _db.Impianti.First(i => i.Id == ticket.ImpiantoId);
            ticket.Impianto.Ticket.Add(ticket);

            ticket.TicketAnagrafica = _db.TicketAnagrafiche.First(t => t.Id == ticket.TicketAnagraficaId);
            ticket.TicketAnagrafica.Ticket.Add(ticket);

            ticket.UtenteCreatore = _db.Utenti.First(u => u.Id == ticket.UtenteCreatoreId);
            ticket.UtenteCreatore.TicketCreati.Add(ticket);
        }

        private void Collega(Pagamento pagamento, Ticket ticket)
        {
            pagamento.Id = _db.Pagamenti.Count == 0 ? 1 : _db.Pagamenti.Max(p => p.Id) + 1;
            pagamento.TicketId = ticket.Id;
            pagamento.Ticket = ticket;
            pagamento.RegistratoDa = _db.Utenti.FirstOrDefault(u => u.Id == pagamento.RegistratoDaId);
            pagamento.RegistratoDa?.PagamentiRegistrati.Add(pagamento);
            _db.Pagamenti.Add(pagamento);
        }

        private void SalvaConCodice(Ticket ticket)
        {
            var ultimo = _db.Tickets.AsQueryable().Progressivi().FirstOrDefault();

            ticket.Id = _db.Tickets.Count == 0 ? 1 : _db.Tickets.Max(t => t.Id) + 1;
            ticket.Codice = CodiceTicket.Successivo(ticket.DataCreazione, ultimo);
            ticket.RowVersion = _db.NuovaVersione();
            _db.Tickets.Add(ticket);
        }
    }
}
