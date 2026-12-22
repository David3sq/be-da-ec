namespace Electro.Domain.Shared
{
    public record CoordinateBancarie(string Intestatario, string Iban)
    {
        public static readonly CoordinateBancarie Assenti = new(string.Empty, string.Empty);

        public bool Presenti => this != Assenti;

        public static CoordinateBancarie Da(string? intestatario, string? iban)
        {
            if (string.IsNullOrWhiteSpace(intestatario) && string.IsNullOrWhiteSpace(iban))
                return Assenti;

            if (string.IsNullOrWhiteSpace(intestatario) || string.IsNullOrWhiteSpace(iban))
                throw new InvalidOperationException("Per il bonifico servono sia Bonifico:Intestatario sia Bonifico:Iban: ne manca uno.");

            var normalizzato = RegoleIban.Normalizza(iban);

            if (!RegoleIban.Valido(normalizzato))
                throw new InvalidOperationException("Bonifico:Iban non è un IBAN valido: controlla di averlo scritto giusto.");

            return new CoordinateBancarie(intestatario.Trim(), normalizzato);
        }
    }
}
