// Graph Controller
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GraphController : ControllerBase
    {
        private readonly IGraphService _graphService;
        private readonly ILogger<GraphController> _logger;

        public GraphController(IGraphService graphService, ILogger<GraphController> logger)
        {
            _graphService = graphService;
            _logger = logger;
        }

        [HttpPost("relationships")]
        public async Task<ActionResult<Relationship>> CreateRelationship([FromBody] CreateRelationshipRequest request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var relationship = await _graphService.CreateRelationshipAsync(request, userId);
            return CreatedAtAction(nameof(GetRelationships), new { memoryId = request.SourceId }, relationship);
        }

        [HttpGet("relationships")]
        public async Task<ActionResult<List<Relationship>>> GetRelationships([FromQuery] string memoryId)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var relationships = await _graphService.GetRelationshipsAsync(memoryId, userId);
            return Ok(relationships);
        }

        [HttpGet("connected")]
        public async Task<ActionResult<List<MemoryNode>>> GetConnectedMemories([FromQuery] string memoryId, [FromQuery] int depth = 1)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var memories = await _graphService.GetConnectedMemoriesAsync(memoryId, userId, depth);
            return Ok(memories);
        }

        [HttpGet("analytics")]
        public async Task<ActionResult<GraphAnalytics>> GetAnalytics()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var analytics = await _graphService.GetGraphAnalyticsAsync(userId);
            return Ok(analytics);
        }

        [HttpGet("cluster")]
        public async Task<ActionResult<List<MemoryNode>>> GetCluster([FromQuery] string memoryId)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cluster = await _graphService.GetClusterAsync(memoryId, userId);
            return Ok(cluster);
        }

        [HttpGet("path")]
        public async Task<ActionResult<List<MemoryNode>>> FindPath([FromQuery] string sourceId, [FromQuery] string targetId)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var path = await _graphService.FindPathAsync(sourceId, targetId, userId);
            return Ok(path);
        }

        [HttpDelete("relationships/{relationshipId}")]
        public async Task<IActionResult> DeleteRelationship(string relationshipId)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _graphService.DeleteRelationshipAsync(relationshipId, userId);
            return NoContent();
        }
    }
}
