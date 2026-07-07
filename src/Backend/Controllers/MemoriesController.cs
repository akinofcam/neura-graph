// Memory Controller
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MemoriesController : ControllerBase
    {
        private readonly IMemoryService _memoryService;
        private readonly ILogger<MemoriesController> _logger;

        public MemoriesController(IMemoryService memoryService, ILogger<MemoriesController> logger)
        {
            _memoryService = memoryService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<MemoryNode>> CreateMemory([FromBody] CreateMemoryRequest request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memory = await _memoryService.CreateMemoryAsync(request, userId);
            return CreatedAtAction(nameof(GetMemory), new { id = memory.Id }, memory);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemoryNode>> GetMemory(string id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memory = await _memoryService.GetMemoryAsync(id, userId);
            return Ok(memory);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<MemoryNode>> UpdateMemory(string id, [FromBody] UpdateMemoryRequest request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memory = await _memoryService.UpdateMemoryAsync(id, request, userId);
            return Ok(memory);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMemory(string id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _memoryService.DeleteMemoryAsync(id, userId);
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<List<MemoryNode>>> GetRecentMemories([FromQuery] int limit = 20)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memories = await _memoryService.GetRecentMemoriesAsync(userId, limit);
            return Ok(memories);
        }

        [HttpPost("{id}/tags/{tag}")]
        public async Task<ActionResult<MemoryNode>> AddTag(string id, string tag)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memory = await _memoryService.AddTagAsync(id, tag, userId);
            return Ok(memory);
        }

        [HttpDelete("{id}/tags/{tag}")]
        public async Task<ActionResult<MemoryNode>> RemoveTag(string id, string tag)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memory = await _memoryService.RemoveTagAsync(id, tag, userId);
            return Ok(memory);
        }

        [HttpGet("tags/statistics")]
        public async Task<ActionResult<Dictionary<string, int>>> GetTagStatistics()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var stats = await _memoryService.GetTagStatisticsAsync(userId);
            return Ok(stats);
        }
    }
}
