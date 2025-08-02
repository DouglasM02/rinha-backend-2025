using Microsoft.AspNetCore.Mvc;

namespace AppRinha._1___Presentation.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController: ControllerBase
    {
        public HealthController()
        {
            
        }

        [HttpGet]
        [Route("")]
        public IActionResult Health()
        {
            return Ok("Healthy");
        }
    }
}
