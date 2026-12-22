using Electro.Domain.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electro.Core.Services
{
    public class OperazioniService : IOperazioniService
    {
        private readonly ElectroContext _context;

        public OperazioniService(ElectroContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<OperazioneDto>> CreateOperazione(ClaimsPrincipal chiamante, int ticketId, NuovaOperazioneDto dto)
        {
            var ticket = await _context.Tickets
                .VisibiliA(chiamante)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket is null)
            {
                return await _context.Tickets.AnyAsync(t => t.Id == ticketId)
                    ? ServiceResponse<OperazioneDto>.NonPermesso("Non hai accesso a questo ticket")
                    : ServiceResponse<OperazioneDto>.NonTrovato("Ticket non trovato");
            }

            if (ticket.BloccoLavorazione() is { } blocco)
                return ServiceResponse<OperazioneDto>.InConflitto(blocco);

            var operazione = new Operazione();
            dto.ApplicaA(operazione);
            ticket.Operazioni.Add(operazione);
            _context.ControllaVersione(ticket);

            return await Salva(operazione, "Operazione registrata", RegoleTicket.Modificato);
        }

        public async Task<ServiceResponse<OperazioneDto>> UpdateOperazione(ClaimsPrincipal chiamante, int id, AggiornaOperazioneDto dto)
        {
            var operazione = await Trova(chiamante, id);

            if (operazione is null)
                return await NonDisponibile<OperazioneDto>(id);

            if (operazione.BloccoModifica(dto.RowVersion) is { } blocco)
                return ServiceResponse<OperazioneDto>.InConflitto(blocco);

            dto.ApplicaA(operazione);

            return await Salva(operazione, "Operazione aggiornata", RegoleOperazione.Modificata);
        }

        public async Task<ServiceResponse<OperazioneDto>> CompletaOperazione(ClaimsPrincipal chiamante, int id, CompletaOperazioneDto dto)
        {
            var operazione = await Trova(chiamante, id);

            if (operazione is null)
                return await NonDisponibile<OperazioneDto>(id);

            if (operazione.Completa(dto.CostoManodopera.GetValueOrDefault()) is { } blocco)
                return ServiceResponse<OperazioneDto>.InConflitto(blocco);

            return await Salva(operazione, "Operazione completata", RegoleOperazione.Modificata);
        }

        public async Task<ServiceResponse<List<MaterialeUtilizzatoDto>>> GetMateriali(ClaimsPrincipal chiamante, int id)
        {
            var operazione = await Trova(chiamante, id);

            if (operazione is null)
                return await NonDisponibile<List<MaterialeUtilizzatoDto>>(id);

            var materiali = MaterialeUtilizzatoDto.Da(operazione);

            return ServiceResponse<List<MaterialeUtilizzatoDto>>.Riuscito(
                materiali,
                materiali.Count == 0 ? "Nessun materiale registrato" : "Materiali trovati");
        }

        public async Task<ServiceResponse<OperazioneDto>> AggiungiMateriale(ClaimsPrincipal chiamante, int id, NuovoMaterialeUtilizzatoDto dto)
        {
            var operazione = await Trova(chiamante, id);

            if (operazione is null)
                return await NonDisponibile<OperazioneDto>(id);

            if (operazione.BloccoModifica() is { } blocco)
                return ServiceResponse<OperazioneDto>.InConflitto(blocco);

            var materiale = await _context.Materiali.FirstOrDefaultAsync(m => m.Id == dto.MaterialeId && m.IsAttivo);

            if (materiale is null)
            {
                return ServiceResponse<OperazioneDto>.NonValido(
                    new() { [nameof(dto.MaterialeId)] = "Scegliere un materiale attivo." });
            }

            operazione.MaterialiUtilizzati.Add(dto.CreaRiga(materiale));
            _context.ControllaVersione(operazione);

            return await Salva(operazione, "Materiale aggiunto", RegoleOperazione.Modificata);
        }

        public async Task<ServiceResponse<OperazioneDto>> RimuoviMateriale(ClaimsPrincipal chiamante, int id, int rigaId)
        {
            var operazione = await Trova(chiamante, id);

            if (operazione is null)
                return await NonDisponibile<OperazioneDto>(id);

            var riga = operazione.MaterialiUtilizzati.FirstOrDefault(m => m.Id == rigaId);

            if (riga is null)
                return ServiceResponse<OperazioneDto>.NonTrovato("Riga di materiale non trovata in questa operazione");

            if (operazione.BloccoModifica() is { } blocco)
                return ServiceResponse<OperazioneDto>.InConflitto(blocco);

            operazione.MaterialiUtilizzati.Remove(riga);
            _context.ControllaVersione(operazione);

            return await Salva(operazione, "Materiale rimosso", RegoleOperazione.Modificata);
        }

        private Task<Operazione?> Trova(ClaimsPrincipal chiamante, int id) =>
            _context.Operazioni
                .VisibiliA(chiamante)
                .Include(o => o.Ticket)
                .ThenInclude(t => t.Impianto)
                .Include(o => o.MaterialiUtilizzati)
                .ThenInclude(m => m.Materiale)
                .FirstOrDefaultAsync(o => o.Id == id);

        private async Task<ServiceResponse<T>> NonDisponibile<T>(int id) =>
            await _context.Operazioni.AnyAsync(o => o.Id == id)
                ? ServiceResponse<T>.NonPermesso("Non hai accesso a questa operazione")
                : ServiceResponse<T>.NonTrovato("Operazione non trovata");

        private async Task<ServiceResponse<OperazioneDto>> Salva(Operazione operazione, string messaggio, string conflitto)
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ServiceResponse<OperazioneDto>.InConflitto(conflitto);
            }

            return ServiceResponse<OperazioneDto>.Riuscito(OperazioneDto.Da(operazione), messaggio);
        }
    }
}
