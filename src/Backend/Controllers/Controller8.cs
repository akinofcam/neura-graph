using Microsoft.AspNetCore.Mvc;
using NeuraGraph.Services;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Controller8 : ControllerBase
    {
        private readonly ILogger<Controller8> _logger;

        public Controller8(ILogger<Controller8> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { message = "Controller 8" });
        }
    }
}
