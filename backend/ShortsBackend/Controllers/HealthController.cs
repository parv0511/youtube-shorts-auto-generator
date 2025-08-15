using Microsoft.AspNetCore.Mvc;

namespace ShortsBackend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { status = "API is healthy", timestamp = DateTime.UtcNow });
    }
}
