using Electro.Domain.Entities;

namespace Electro.Domain.Dto
{
    public class TipoImpiantoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descrizione { get; set; }
        public bool IsAttivo { get; set; }

        public static TipoImpiantoDto Da(TipoImpianto tipo) => new()
        {
            Id = tipo.Id,
            Nome = tipo.Nome,
            Descrizione = tipo.Descrizione,
            IsAttivo = tipo.IsAttivo
        };
    }
}
