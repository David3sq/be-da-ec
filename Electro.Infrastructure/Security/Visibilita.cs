using Electro.Domain.Entities;
using System.Security.Claims;

namespace Electro.Infrastructure.Security
{
    public static class Visibilita
    {
        public static IQueryable<Ticket> VisibiliA(this IQueryable<Ticket> ticket, ClaimsPrincipal chiamante)
        {
            if (chiamante.EStaff())
                return ticket;

            var utenteId = chiamante.IdUtente();

            return chiamante.ETecnico()
                ? ticket.Where(t => t.Operatori.Any(o => o.UtenteId == utenteId))
                : ticket.Where(t => t.Impianto.ProprietarioId == utenteId);
        }
    }
}
