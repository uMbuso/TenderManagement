using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenderManagementAPI.DTOs.Submission;
using TenderManagementAPI.Services;
using TenderManagementAPI.Services.Interfaces;
namespace TenderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _subService; private readonly ICurrentUserService _currentUser;
        public SubmissionsController(ISubmissionService ss, ICurrentUserService cu) { _subService = ss; _currentUser = cu; }
        [HttpPost]
        public async Task<IActionResult> Create(SubmissionCreateDto dto)
        {
            var userId = _currentUser.UserId.Value;
            var res = await _subService.CreateDraftAsync(dto, userId);
            return Ok(new { success = true, data = res });
        }
        // Additional endpoints omitted for brevity but can be added later.
    }
}
