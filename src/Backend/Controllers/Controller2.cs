using Microsoft.AspNetCore.Mvc;
using NeuraGraph.Services;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Controller2 : ControllerBase
    {
        private readonly ILogger<Controller2> _logger;

        public Controller2(ILogger<Controller2> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { message = "Controller 2" });
        }
    }
}
