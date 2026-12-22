namespace Electro.Domain.Dto
{
    public class AggiornaImpiantoDto : NuovoImpiantoDto
    {
        public byte[]? RowVersion { get; set; }
    }
}
