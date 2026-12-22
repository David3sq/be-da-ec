using Electro.Domain.Entities;
using Electro.Infrastructure.Data;

namespace Electro.Infrastructure.Extensions
{
    public static class ControlloVersioneExtensions
    {
        public static void ControllaVersione(this ElectroContext context, Ticket ticket) =>
            context.Entry(ticket).Property(t => t.Stato).IsModified = true;
    }
}
