using Electro.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Electro.Infrastructure.Security
{
    // Generazione del token JWT, condivisa tra AuthService (reale) e MockAuthService (mock):
    // in entrambi i casi il token e' firmato con la stessa chiave AppSettings:Token,
    // quindi Electro.Core lo accetta allo stesso modo.
    public static class JwtTokenGenerator
    {
        public static string CreateToken(Utente utente, IConfiguration configuration)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utente.Id.ToString()),
                new Claim(ClaimTypes.Name, utente.Username),
                new Claim(ClaimTypes.Role, utente.Role),
                new Claim(ChiChiama.ClaimAbilitato, utente.IsEnabled.ToString())
            };

            SigningCredentials creds = new SigningCredentials(ChiaveJwt.Leggi(configuration), SecurityAlgorithms.HmacSha512Signature);

            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
