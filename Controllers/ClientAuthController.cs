using Microsoft.AspNetCore.Mvc;
using courseProjAPI.Services;
using courseProjAPI.Models;

namespace courseProjAPI.Controllers
{
    [Route("api/client/auth")]
    [ApiController]
    public class ClientAuthController : ControllerBase
    {
        private readonly ClientAuthService _clientAuthService;

        public ClientAuthController(ClientAuthService clientAuthService)
        {
            _clientAuthService = clientAuthService;
        }

        [HttpPost("login")]
        public IActionResult Login(ClientLoginRequest request)
        {
            var token = _clientAuthService.Authenticate(request.Email, request.Phone);
            
            if (token == null)
                return Unauthorized();

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Client client)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registeredClient = await _clientAuthService.Register(client);
            return CreatedAtAction(nameof(Register), new { id = registeredClient.ClientId }, registeredClient);
        }
    }

    public class ClientLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
