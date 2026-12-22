using Electro.AuthJWT.Dto;
using Electro.Domain.Entities;
using Electro.Domain.Interfaces;
using Electro.Domain.Shared;
using Electro.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Electro.AuthJWT.Controllers
{
    [ApiController]
    [Route("api/auth")]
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

        [HttpPut("password")]
        [EndpointDescription("Change Password")]
        public async Task<ActionResult<ServiceResponse<string>>> ChangePassword(CambioPasswordDto dto)
        {
            var response = await auth.ChangePassword(User.IdUtente(), dto.PasswordAttuale, dto.NuovaPassword);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}
