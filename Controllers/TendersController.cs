using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using TenderManagementAPI.Services;
namespace TenderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TendersController : ControllerBase
    {
        private readonly ITenderService _tenderService; private readonly ICurrentUserService _currentUser;
        public TendersController(ITenderService ts, ICurrentUserService cu) { _tenderService = ts; _currentUser = cu; }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
                var res = await _tenderService.UploadDocumentAsync(file, userId);
                return Ok(new { success = true, data = res });
            }
            catch (ArgumentException ex) { return BadRequest(new { success = false, message = ex.Message }); }
        }
    }
}
