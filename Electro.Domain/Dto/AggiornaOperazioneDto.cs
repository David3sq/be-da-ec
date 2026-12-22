namespace Electro.Domain.Dto
{
    public class AggiornaOperazioneDto : NuovaOperazioneDto
    {
        public byte[]? RowVersion { get; set; }
    }
}
