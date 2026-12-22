using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Electro.Infrastructure.Security
{
    public static class ChiaveJwt
    {
        private const string Impostazione = "AppSettings:Token";
        private const int LunghezzaMinima = 64;

        public static SymmetricSecurityKey Leggi(IConfiguration configuration)
        {
            var chiave = configuration[Impostazione];

            if (string.IsNullOrWhiteSpace(chiave) || Encoding.UTF8.GetByteCount(chiave) < LunghezzaMinima)
            {
                throw new InvalidOperationException(
                    $"Chiave JWT mancante o più corta di {LunghezzaMinima} caratteri. " +
                    $"In sviluppo: dotnet user-secrets set \"{Impostazione}\" \"<chiave>\" --project Electro.AuthJWT (vale anche per Electro.Core). " +
                    "In produzione: variabile d'ambiente AppSettings__Token.");
            }

            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chiave));
        }
    }
}
