using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFPRP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                Application = "EnterpriseFileProcessing",
                Status = "Healthy",
                Message = "Application is running successfully"
            });
        }

        [HttpGet("status")]
        public IActionResult GetHealthStatus()
        {
            return Ok(new
            {
                Application = "EnterpriseFileProcessing",
                Status = "Operational",
                Message = "Application is Operational",
                TimeStampUtc = DateTimeOffset.UtcNow
            });
        }
    }
}
