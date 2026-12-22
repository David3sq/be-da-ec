using Electro.Domain.Entities;

namespace Electro.Domain.Shared
{
    public static class OperazioneExtensions
    {
        public static IEnumerable<Operazione> InOrdineDiData(this IEnumerable<Operazione> operazioni) =>
            operazioni
                .OrderBy(o => (o.DataIntervento ?? o.DataCompletamento ?? DateTime.MaxValue).Date)
                .ThenBy(o => o.Id);
    }
}
