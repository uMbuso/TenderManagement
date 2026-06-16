using System.Security.Claims; using TenderManagementAPI.Services.Interfaces;
namespace TenderManagementAPI.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;
        public CurrentUserService(IHttpContextAccessor http) => _http = http;
        public int? UserId { get { var claim = _http.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier); return claim != null && int.TryParse(claim.Value, out var id) ? id : null; } }
        public string? Email => _http.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;
        public string? Role => _http.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
        public bool IsAuthenticated => _http.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    }
    public interface ICurrentUserService { int? UserId { get; } string? Email { get; } string? Role { get; } bool IsAuthenticated { get; } }
}
