// Search Service - Full-text and semantic search
using NeuraGraph.Models;
using NeuraGraph.Repositories;

namespace NeuraGraph.Services
{
    public interface ISearchService
    {
        Task<List<SearchResult>> FullTextSearchAsync(string query, string userId, int limit = 20);
        Task<List<SearchResult>> SemanticSearchAsync(string query, string userId, int limit = 20);
        Task<List<SearchResult>> AdvancedSearchAsync(AdvancedSearchFilter filters, string userId);
        Task IndexMemoryAsync(MemoryNode memory);
        Task UpdateIndexAsync(MemoryNode memory);
        Task RemoveFromIndexAsync(string memoryId);
    }

    public class SearchService : ISearchService
    {
        private readonly IMemoryRepository _memoryRepository;
        private readonly IAIService _aiService;
        private readonly ISearchRepository _searchRepository;
        private readonly ILogger<SearchService> _logger;

        public SearchService(
            IMemoryRepository memoryRepository,
            IAIService aiService,
            ISearchRepository searchRepository,
            ILogger<SearchService> logger)
        {
            _memoryRepository = memoryRepository;
            _aiService = aiService;
            _searchRepository = searchRepository;
            _logger = logger;
        }

        public async Task<List<SearchResult>> FullTextSearchAsync(string query, string userId, int limit = 20)
        {
            var results = await _searchRepository.FullTextSearchAsync(query, userId, limit);
            return results;
        }

        public async Task<List<SearchResult>> SemanticSearchAsync(string query, string userId, int limit = 20)
        {
            // Generate embedding for query
            var queryEmbedding = await _aiService.GenerateEmbeddingAsync(query);
            
            // Get all user memories
            var memories = await _memoryRepository.GetAllByUserAsync(userId);
            
            // Calculate similarity scores
            var results = memories
                .Select(m => new
                {
                    Memory = m,
                    Score = CalculateSimilarity(queryEmbedding, m.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(limit)
                .Select(x => new SearchResult
                {
                    Memory = x.Memory,
                    Score = x.Score,
                    Type = "semantic"
                })
                .ToList();

            return results;
        }

        public async Task<List<SearchResult>> AdvancedSearchAsync(AdvancedSearchFilter filters, string userId)
        {
            return await _searchRepository.AdvancedSearchAsync(filters, userId);
        }

        public async Task IndexMemoryAsync(MemoryNode memory)
        {
            await _searchRepository.IndexAsync(memory);
            _logger.LogInformation($"Memory indexed: {memory.Id}");
        }

        public async Task UpdateIndexAsync(MemoryNode memory)
        {
            await _searchRepository.UpdateIndexAsync(memory);
        }

        public async Task RemoveFromIndexAsync(string memoryId)
        {
            await _searchRepository.RemoveFromIndexAsync(memoryId);
        }

        private double CalculateSimilarity(float[] vec1, float[] vec2)
        {
            if (vec1 == null || vec2 == null || vec1.Length != vec2.Length)
                return 0;

            // Cosine similarity
            double dotProduct = 0;
            double magnitude1 = 0;
            double magnitude2 = 0;

            for (int i = 0; i < vec1.Length; i++)
            {
                dotProduct += vec1[i] * vec2[i];
                magnitude1 += vec1[i] * vec1[i];
                magnitude2 += vec2[i] * vec2[i];
            }

            magnitude1 = Math.Sqrt(magnitude1);
            magnitude2 = Math.Sqrt(magnitude2);

            if (magnitude1 == 0 || magnitude2 == 0)
                return 0;

            return dotProduct / (magnitude1 * magnitude2);
        }
    }

    public class SearchResult
    {
        public MemoryNode Memory { get; set; }
        public double Score { get; set; }
        public string Type { get; set; } // "fulltext" or "semantic"
        public List<string> Highlights { get; set; }
    }

    public class AdvancedSearchFilter
    {
        public string Query { get; set; }
        public List<string> Tags { get; set; }
        public string Category { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Sentiment { get; set; }
        public int Limit { get; set; } = 20
;
    }
}
