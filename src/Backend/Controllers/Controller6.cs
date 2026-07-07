using Microsoft.AspNetCore.Mvc;
using NeuraGraph.Services;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Controller6 : ControllerBase
    {
        private readonly ILogger<Controller6> _logger;

        public Controller6(ILogger<Controller6> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { message = "Controller 6" });
        }
    }
}
