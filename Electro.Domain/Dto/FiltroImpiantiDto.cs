using Electro.Domain.Entities;
using Electro.Domain.Models;

namespace Electro.Domain.Dto
{
    public class FiltroImpiantiDto
    {
        public StatoImpianto? Stato { get; set; }
        public int? TipoId { get; set; }
        public int? ProprietarioId { get; set; }

        public IQueryable<Impianto> Applica(IQueryable<Impianto> impianti)
        {
            if (Stato is { } stato)
                impianti = impianti.Where(i => i.Stato == stato);

            if (TipoId is { } tipoId)
                impianti = impianti.Where(i => i.TipoImpiantoId == tipoId);

            if (ProprietarioId is { } proprietarioId)
                impianti = impianti.Where(i => i.ProprietarioId == proprietarioId);

            return impianti
                .OrderBy(i => i.Nome)
                .ThenBy(i => i.Id);
        }
    }
}
