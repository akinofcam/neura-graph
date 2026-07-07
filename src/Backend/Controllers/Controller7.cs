using Microsoft.AspNetCore.Mvc;
using NeuraGraph.Services;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Controller7 : ControllerBase
    {
        private readonly ILogger<Controller7> _logger;

        public Controller7(ILogger<Controller7> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { message = "Controller 7" });
        }
    }
}
