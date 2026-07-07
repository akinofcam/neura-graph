using Microsoft.AspNetCore.Mvc;
using NeuraGraph.Services;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Controller5 : ControllerBase
    {
        private readonly ILogger<Controller5> _logger;

        public Controller5(ILogger<Controller5> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { message = "Controller 5" });
        }
    }
}
