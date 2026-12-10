using Electro.AuthJWT.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Electro.AuthJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "UserEnabled")]
    public class AuthController : ControllerBase
    {
        // Interfaccia: in base al flag "Mock" arriva il servizio reale o quello mock.
        private readonly IAuthService auth;

        public AuthController(IAuthService auth)
        {
            this.auth = auth;
        }

        [HttpPost("register")]
        [EndpointDescription("User Register")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<int>>> Register(UtentiDto utenti)
        {
            var response = await auth.Register(
                new Utente { Username = utenti.Username }, utenti.Password
            );
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }


        [HttpPost("login")]
        [EndpointDescription("User Login")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> Login(UtentiDto utenti)
        {
            var response = await auth.Login(utenti.Username, utenti.Password);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPut("Delete Account")]
        [EndpointDescription("Delete Account")]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteAccount(UtentiDto utenti)
        {
            var response = await auth.DeleteAccount(utenti.Username, utenti.Password);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("Change Password")]
        [EndpointDescription("Change Password")]
        public async Task<ActionResult<ServiceResponse<string>>> ChangePassword(CambioPasswordDto dto)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var utenteId))
            {
                return Unauthorized();
            }

            var response = await auth.ChangePassword(utenteId, dto.PasswordAttuale, dto.NuovaPassword);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("Enable User")]
        [EndpointDescription("Enable User")]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<ServiceResponse<bool>>> EnableUser(UtentiDto utenti)
        {
            var response = await auth.EnableUser(utenti.Username);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("Disable User")]
        [EndpointDescription("Disable User")]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<ServiceResponse<bool>>> DisableUser(UtentiDto utenti)
        {
            var response = await auth.DisableUser(utenti.Username);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}
