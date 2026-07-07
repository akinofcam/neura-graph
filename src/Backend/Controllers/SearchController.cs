// Search Controller
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NeuraGraph.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;
        private readonly ILogger<SearchController> _logger;

        public SearchController(ISearchService searchService, ILogger<SearchController> logger)
        {
            _searchService = searchService;
            _logger = logger;
        }

        [HttpGet("full-text")]
        public async Task<ActionResult<List<SearchResult>>> FullTextSearch([FromQuery] string query, [FromQuery] int limit = 20)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var results = await _searchService.FullTextSearchAsync(query, userId, limit);
            return Ok(results);
        }

        [HttpPost("semantic")]
        public async Task<ActionResult<List<SearchResult>>> SemanticSearch([FromBody] SemanticSearchRequest request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var results = await _searchService.SemanticSearchAsync(request.Query, userId, request.Limit ?? 20);
            return Ok(results);
        }

        [HttpPost("advanced")]
        public async Task<ActionResult<List<SearchResult>>> AdvancedSearch([FromBody] AdvancedSearchFilter filter)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var results = await _searchService.AdvancedSearchAsync(filter, userId);
            return Ok(results);
        }
    }

    public class SemanticSearchRequest
    {
        public string Query { get; set; }
        public int? Limit { get; set; }
    }
}
