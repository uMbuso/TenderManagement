using Microsoft.AspNetCore.Mvc; using TenderManagementAPI.DTOs.Auth; using TenderManagementAPI.Services.Interfaces;
namespace TenderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try { return Ok(await _authService.LoginAsync(request)); }
            catch (UnauthorizedAccessException ex) { return Unauthorized(new { success = false, message = ex.Message }); }
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            try { return Ok(await _authService.RegisterAsync(request)); }
            catch (InvalidOperationException ex) { return BadRequest(new { success = false, message = ex.Message }); }
        }
    }
}
