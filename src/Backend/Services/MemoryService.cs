// Memory Service - Core business logic for memory management
using NeuraGraph.Shared.Models;
using NeuraGraph.Data;
using NeuraGraph.Repositories;
using NeuraGraph.Utilities;
using Microsoft.EntityFrameworkCore;

namespace NeuraGraph.Services
{
    public interface IMemoryService
    {
        Task<MemoryNode> CreateMemoryAsync(CreateMemoryRequest request, string userId);
        Task<MemoryNode> UpdateMemoryAsync(string id, UpdateMemoryRequest request, string userId);
        Task<MemoryNode> GetMemoryAsync(string id, string userId);
        Task<List<MemoryNode>> SearchMemoriesAsync(MemorySearchQuery query, string userId);
        Task<List<MemoryNode>> GetRecentMemoriesAsync(string userId, int limit = 20);
        Task<bool> DeleteMemoryAsync(string id, string userId);
        Task<MemoryNode> AddTagAsync(string memoryId, string tag, string userId);
        Task<MemoryNode> RemoveTagAsync(string memoryId, string tag, string userId);
        Task<Dictionary<string, int>> GetTagStatisticsAsync(string userId);
    }

    public class MemoryService : IMemoryService
    {
        private readonly IMemoryRepository _memoryRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly IAIService _aiService;
        private readonly ILogger<MemoryService> _logger;
        private readonly ApplicationDbContext _dbContext;

        public MemoryService(
            IMemoryRepository memoryRepository,
            IEncryptionService encryptionService,
            IAIService aiService,
            ILogger<MemoryService> logger,
            ApplicationDbContext dbContext)
        {
            _memoryRepository = memoryRepository;
            _encryptionService = encryptionService;
            _aiService = aiService;
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<MemoryNode> CreateMemoryAsync(CreateMemoryRequest request, string userId)
        {
            try
            {
                // Generate embeddings
                var embedding = await _aiService.GenerateEmbeddingAsync(request.Content);
                
                // Extract entities
                var keywords = await _aiService.ExtractKeywordsAsync(request.Content);
                
                // Generate summary
                var summary = await _aiService.SummarizeContentAsync(request.Content);
                
                // Analyze sentiment
                var sentiment = await _aiService.AnalyzeSentimentAsync(request.Content);

                var memory = new MemoryNode
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Title = request.Title,
                    Content = _encryptionService.Encrypt(request.Content),
                    Summary = summary,
                    Embedding = embedding,
                    Sentiment = sentiment,
                    Tags = request.Tags ?? new List<string>(),
                    Category = request.Category,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                    ImportanceScore = 0.5,
                    Confidence = 1.0,
                    Language = DetectLanguage(request.Content),
                    TokenCount = CountTokens(request.Content)
                };

                await _memoryRepository.AddAsync(memory);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation($"Memory created: {memory.Id} for user: {userId}");
                return memory;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating memory: {ex.Message}");
                throw;
            }
        }

        public async Task<MemoryNode> UpdateMemoryAsync(string id, UpdateMemoryRequest request, string userId)
        {
            var memory = await _memoryRepository.GetByIdAsync(id);
            
            if (memory == null || memory.UserId != userId)
                throw new UnauthorizedAccessException("Memory not found or access denied");

            memory.Title = request.Title;
            memory.Content = _encryptionService.Encrypt(request.Content);
            memory.Updated = DateTime.UtcNow;
            memory.Tags = request.Tags ?? memory.Tags;

            // Update embeddings and summary
            memory.Embedding = await _aiService.GenerateEmbeddingAsync(request.Content);
            memory.Summary = await _aiService.SummarizeContentAsync(request.Content);

            await _memoryRepository.UpdateAsync(memory);
            await _dbContext.SaveChangesAsync();

            return memory;
        }

        public async Task<MemoryNode> GetMemoryAsync(string id, string userId)
        {
            var memory = await _memoryRepository.GetByIdAsync(id);
            
            if (memory == null || memory.UserId != userId)
                throw new UnauthorizedAccessException("Memory not found");

            return memory;
        }

        public async Task<List<MemoryNode>> SearchMemoriesAsync(MemorySearchQuery query, string userId)
        {
            return await _memoryRepository.SearchAsync(query, userId);
        }

        public async Task<List<MemoryNode>> GetRecentMemoriesAsync(string userId, int limit = 20)
        {
            return await _memoryRepository.GetRecentAsync(userId, limit);
        }

        public async Task<bool> DeleteMemoryAsync(string id, string userId)
        {
            var memory = await _memoryRepository.GetByIdAsync(id);
            
            if (memory == null || memory.UserId != userId)
                throw new UnauthorizedAccessException("Cannot delete memory");

            await _memoryRepository.DeleteAsync(id);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<MemoryNode> AddTagAsync(string memoryId, string tag, string userId)
        {
            var memory = await GetMemoryAsync(memoryId, userId);
            
            if (!memory.Tags.Contains(tag))
            {
                memory.Tags.Add(tag);
                await _memoryRepository.UpdateAsync(memory);
                await _dbContext.SaveChangesAsync();
            }

            return memory;
        }

        public async Task<MemoryNode> RemoveTagAsync(string memoryId, string tag, string userId)
        {
            var memory = await GetMemoryAsync(memoryId, userId);
            memory.Tags.Remove(tag);
            
            await _memoryRepository.UpdateAsync(memory);
            await _dbContext.SaveChangesAsync();

            return memory;
        }

        public async Task<Dictionary<string, int>> GetTagStatisticsAsync(string userId)
        {
            var memories = await _memoryRepository.GetAllByUserAsync(userId);
            var tagStats = new Dictionary<string, int>();

            foreach (var memory in memories)
            {
                foreach (var tag in memory.Tags)
                {
                    if (tagStats.ContainsKey(tag))
                        tagStats[tag]++;
                    else
                        tagStats[tag] = 1;
                }
            }

            return tagStats;
        }

        private string DetectLanguage(string content)
        {
            // Simplified language detection - would use language detection library
            return "en";
        }

        private int CountTokens(string content)
        {
            // Estimate tokens (roughly 1 token per 4 characters)
            return (content.Length / 4) + 1;
        }
    }

    public class CreateMemoryRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public List<string> Tags { get; set; }
    }

    public class UpdateMemoryRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public List<string> Tags { get; set; }
    }

    public class MemorySearchQuery
    {
        public string Query { get; set; }
        public List<string> Tags { get; set; }
        public string Category { get; set; }
        public int Limit { get; set; } = 20;
        public int Offset { get; set; } = 0;
    }
}
