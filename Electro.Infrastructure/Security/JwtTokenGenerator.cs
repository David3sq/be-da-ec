using Electro.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Electro.Infrastructure.Security
{
    // Generazione del token JWT, condivisa tra AuthService (reale) e MockAuthService (mock):
    // in entrambi i casi il token e' firmato con la stessa chiave AppSettings:Token,
    // quindi Electro.Core lo accetta allo stesso modo.
    public static class JwtTokenGenerator
    {
        public static string CreateToken(Utente utente, IConfiguration configuration)
        {
            var tokenKey = configuration.GetSection("AppSettings:Token").Value;

            if (string.IsNullOrEmpty(tokenKey))
            {
                throw new InvalidOperationException("Il valore del token non è configurato correttamente.");
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utente.Id.ToString()),
                new Claim(ClaimTypes.Name, utente.Username),
                new Claim(ClaimTypes.Role, utente.Role),
                new Claim(ChiChiama.ClaimAbilitato, utente.IsEnabled.ToString())
            };

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));

            SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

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
