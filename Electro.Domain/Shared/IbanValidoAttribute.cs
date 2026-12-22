using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Electro.Domain.Shared
{
    public class IbanValidoAttribute : ValidationAttribute
    {
        private const int LunghezzaItaliana = 27;

        public static string Normalizza(string iban) =>
            string.Concat(iban.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();

        public override bool IsValid(object? value)
        {
            if (value is not string testo || string.IsNullOrWhiteSpace(testo))
                return true;

            var iban = Normalizza(testo);

            if (!Regex.IsMatch(iban, "^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$"))
                return false;

            if (iban.StartsWith("IT", StringComparison.Ordinal) && iban.Length != LunghezzaItaliana)
                return false;

            return Resto(iban[4..] + iban[..4]) == 1;
        }

        private static int Resto(string caratteri)
        {
            var resto = 0;

            foreach (var carattere in caratteri)
            {
                resto = char.IsAsciiDigit(carattere)
                    ? (resto * 10 + (carattere - '0')) % 97
                    : (resto * 100 + (carattere - 'A' + 10)) % 97;
            }

            return resto;
        }
    }
}
