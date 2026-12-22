using Electro.Domain.Entities;
using Electro.Domain.Shared;
using System.Security.Claims;

namespace Electro.Infrastructure.Security
{
    public static class Visibilita
    {
        public static VistaTicket Vista(this ClaimsPrincipal chiamante)
        {
            if (chiamante.EStaff())
                return VistaTicket.Ufficio;

            return chiamante.ETecnico() ? VistaTicket.Tecnico : VistaTicket.Cliente;
        }

        public static IQueryable<Ticket> VisibiliA(this IQueryable<Ticket> ticket, ClaimsPrincipal chiamante)
        {
            if (chiamante.EStaff())
                return ticket;

            var utenteId = chiamante.IdUtente();

            return chiamante.ETecnico()
                ? ticket.Where(t => t.Operatori.Any(o => o.UtenteId == utenteId))
                : ticket.Where(t => t.Impianto.ProprietarioId == utenteId);
        }

        public static IQueryable<Operazione> VisibiliA(this IQueryable<Operazione> operazioni, ClaimsPrincipal chiamante)
        {
            if (chiamante.EStaff())
                return operazioni;

            var utenteId = chiamante.IdUtente();

            return operazioni.Where(o => o.Ticket.Operatori.Any(t => t.UtenteId == utenteId));
        }

        public static IQueryable<Impianto> VisibiliA(this IQueryable<Impianto> impianti, ClaimsPrincipal chiamante)
        {
            if (chiamante.EStaff())
                return impianti;

            var utenteId = chiamante.IdUtente();

            return chiamante.ETecnico()
                ? impianti.Where(i => i.Ticket.Any(t => t.Operatori.Any(o => o.UtenteId == utenteId)))
                : impianti.Where(i => i.ProprietarioId == utenteId);
        }

        public static IQueryable<TipoImpianto> VisibiliA(this IQueryable<TipoImpianto> tipi, ClaimsPrincipal chiamante) =>
            chiamante.ECliente() ? tipi.Where(t => t.IsAttivo) : tipi;

        public static IQueryable<TicketAnagrafica> VisibiliA(this IQueryable<TicketAnagrafica> tipologie, ClaimsPrincipal chiamante) =>
            chiamante.ECliente() ? tipologie.Where(t => t.IsAttivo) : tipologie;
    }
}
