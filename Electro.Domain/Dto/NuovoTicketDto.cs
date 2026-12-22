using Electro.Domain.Entities;
using Electro.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Electro.Domain.Dto
{
    public class NuovoTicketDto
    {
        [Required(ErrorMessage = "L'impianto è obbligatorio.")]
        public int? ImpiantoId { get; set; }

        [Required(ErrorMessage = "La tipologia di richiesta è obbligatoria.")]
        public int? TipologiaId { get; set; }

        [MaxLength(200, ErrorMessage = "Le note possono avere al massimo {1} caratteri.")]
        public string? Note { get; set; }

        public Dictionary<string, string> Controlla(Impianto? impianto, TicketAnagrafica? tipologia)
        {
            var errori = new Dictionary<string, string>();

            if (impianto is null)
                errori[nameof(ImpiantoId)] = "Impianto non trovato.";
            else if (impianto.Stato == StatoImpianto.Dismesso)
                errori[nameof(ImpiantoId)] = "L'impianto è dismesso: non si possono aprire nuove richieste.";

            if (tipologia is not { IsAttivo: true })
                errori[nameof(TipologiaId)] = "Scegliere una tipologia di richiesta attiva.";

            return errori;
        }

        public void ApplicaA(Ticket ticket)
        {
            ticket.ImpiantoId = ImpiantoId.GetValueOrDefault();
            ticket.TicketAnagraficaId = TipologiaId.GetValueOrDefault();
            ticket.Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim();
        }
    }
}
