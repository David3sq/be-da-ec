namespace Electro.Domain.Dto
{
    public class PagamentoOnlineDto
    {
        public string Url { get; set; } = string.Empty;
        public decimal Importo { get; set; }
        public DateTime Scadenza { get; set; }
    }
}
