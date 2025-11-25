using Microsoft.AspNetCore.Mvc;
using courseProjAPI.Services;
using courseProjAPI.Models.Requests;

namespace courseProjAPI.Controllers
{
    [Route("api/user/auth")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public UserAuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login(courseProjAPI.Models.Requests.LoginRequest request)
        {
            var token = _authService.Authenticate(request.Email, request.Password);
            
            if (token == null)
                return Unauthorized();

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegistrationRequest request)
        {
            try
            {
                var registeredUser = await _authService.Register(request);
                var token = _authService.Authenticate(request.Email, request.Password);
                return Ok(new { user = registeredUser, token });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
