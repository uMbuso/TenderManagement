using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using TenderManagementAPI.Services;
namespace TenderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService; private readonly ICurrentUserService _currentUser;
        public DashboardController(IDashboardService ds, ICurrentUserService cu) { _dashboardService = ds; _currentUser = cu; }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var stats = await _dashboardService.GetDashboardStatsAsync(_currentUser.UserId.Value);
            return Ok(new { success = true, data = stats });
        }
    }
}
