using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Data;
using Electro.Infrastructure.Extensions;
using Electro.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Electro.AuthJWT.Services
{
    public class AuthService : IAuthService
    {
		private readonly ElectroContext _context;
		private readonly IConfiguration _configuration;
		public AuthService(ElectroContext context, IConfiguration configuration)
		{
			_context = context;
			_configuration = configuration;
		}

		public async Task<ServiceResponse<int>> Register (Utente utenti, string password)
		{
			var response = new ServiceResponse<int>();
            utenti.Email = utenti.Email.EmailNormalizzata();

            if (await UserExists(utenti.Email))
			{
				response.Message = RegoleUtente.GiaRegistrato;
				response.Success = false;
				return response;
			}
			
			CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

            utenti.PasswordHash = passwordHash;
            utenti.PasswordSalt = passwordSalt;
            utenti.Role = Ruolo.User;

            _context.Utenti.Add(utenti);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.ViolaUnicita())
            {
                response.Message = RegoleUtente.GiaRegistrato;
                response.Success = false;
                return response;
            }

            response.Data = utenti.Id;
            response.Success = true;
            response.Message = "Utente registrato con successo.";
            
            return response;
		}

		public async Task<ServiceResponse<string>> Login(string email, string password)
		{
			var response = new ServiceResponse<string>();
			email = email.EmailNormalizzata();
			var utente = await _context.Utenti
				.FirstOrDefaultAsync(u => u.Email.ToLower().Equals(email));
			if (utente is null)
			{
				response.Success = false;
				response.Message = "User not found";
			}
			else if(!VerifyPasswordHash(password, utente.PasswordHash, utente.PasswordSalt))
			{
				response.Success = false;
				response.Message = "Wrong password";
			}
			else
			{
				response.Data = CreateToken(utente);
			}
			//imposta la variabile globale che indica l'identificativo dell utente ID
			return response;
		}

		public async Task<bool> UserExists(string email)
		{
			return await _context.Utenti.AnyAsync( c => c.Email.ToLower() == email.ToLower());
		}

		
		// Metodo per creare l'hash della password
		private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
		{
			using (var hmac = new System.Security.Cryptography.HMACSHA512())
			{
				passwordSalt = hmac.Key;
				passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
			}
		}
		
		// Metodo per creare il token JWT.
		// La logica sta in JwtTokenGenerator (Electro.Infrastructure), condivisa con
		// MockAuthService: cosi' il token e' identico in modalita' reale e mock.
		private string CreateToken(Utente utenti) => JwtTokenGenerator.CreateToken(utenti, _configuration);

		private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
		{
			using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt))
			{
				var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
				return computedHash.SequenceEqual(passwordHash);
			}
		}

        // In questo caso l'utente lo prendiamo dal token (claim NameIdentifier)
        public async Task<ServiceResponse<string>> ChangePassword(int utenteId, string passwordAttuale, string nuovaPassword)
        {
            var response = new ServiceResponse<string>
            {
                Message = "Password not changed",
                Success = false
            };

            if (string.IsNullOrWhiteSpace(nuovaPassword))
            {
                response.Message = "New password cannot be empty";
                return response;
            }

            var user = await _context.Utenti.FirstOrDefaultAsync(u => u.Id == utenteId);

            if (user is null || !VerifyPasswordHash(passwordAttuale, user.PasswordHash, user.PasswordSalt))
            {
                response.Message = "Wrong password";
                return response;
            }

            CreatePasswordHash(nuovaPassword, out byte[] passwordHash, out byte[] passwordSalt);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            await _context.SaveChangesAsync();

            response.Message = "Password changed successfully.";
            response.Success = true;

            return response;
        }
    }
}
