namespace Electro.Domain.Dto
{
    public class PaginaDto<T>
    {
        public List<T> Elementi { get; set; } = [];
        public int Pagina { get; set; }
        public int Totale { get; set; }
        public int TotalePagine => (Totale + Paginazione.Dimensione - 1) / Paginazione.Dimensione;
    }

    public static class Paginazione
    {
        public const int Dimensione = 20;

        public static IQueryable<T> Pagina<T>(this IQueryable<T> query, int pagina) =>
            query.Skip((pagina - 1) * Dimensione).Take(Dimensione);
    }
}
