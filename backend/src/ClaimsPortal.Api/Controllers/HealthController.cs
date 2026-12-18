using Microsoft.AspNetCore.Mvc;

namespace ClaimsPortal.Api.Controllers;

/// <summary>서버가 살아 있는지 확인하는 가장 단순한 엔드포인트.</summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", timeUtc = DateTime.UtcNow });
}
