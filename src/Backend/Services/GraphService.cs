// Graph Service - Relationship management and graph analytics
using NeuraGraph.Models;
using NeuraGraph.Repositories;

namespace NeuraGraph.Services
{
    public interface IGraphService
    {
        Task<Relationship> CreateRelationshipAsync(CreateRelationshipRequest request, string userId);
        Task<List<MemoryNode>> GetConnectedMemoriesAsync(string memoryId, string userId, int depth = 1);
        Task<List<Relationship>> GetRelationshipsAsync(string memoryId, string userId);
        Task<GraphAnalytics> GetGraphAnalyticsAsync(string userId);
        Task<List<MemoryNode>> GetClusterAsync(string memoryId, string userId);
        Task<List<MemoryNode>> FindPathAsync(string sourceId, string targetId, string userId);
        Task<bool> DeleteRelationshipAsync(string relationshipId, string userId);
    }

    public class GraphService : IGraphService
    {
        private readonly IRelationshipRepository _relationshipRepository;
        private readonly IMemoryRepository _memoryRepository;
        private readonly ILogger<GraphService> _logger;

        public GraphService(
            IRelationshipRepository relationshipRepository,
            IMemoryRepository memoryRepository,
            ILogger<GraphService> logger)
        {
            _relationshipRepository = relationshipRepository;
            _memoryRepository = memoryRepository;
            _logger = logger;
        }

        public async Task<Relationship> CreateRelationshipAsync(CreateRelationshipRequest request, string userId)
        {
            var source = await _memoryRepository.GetByIdAsync(request.SourceId);
            var target = await _memoryRepository.GetByIdAsync(request.TargetId);

            if (source?.UserId != userId || target?.UserId != userId)
                throw new UnauthorizedAccessException("Cannot create relationship");

            var relationship = new Relationship
            {
                Id = Guid.NewGuid().ToString(),
                SourceId = request.SourceId,
                TargetId = request.TargetId,
                Type = request.Type,
                Strength = request.Strength ?? 0.5,
                UserId = userId,
                Created = DateTime.UtcNow
            };

            await _relationshipRepository.AddAsync(relationship);
            return relationship;
        }

        public async Task<List<MemoryNode>> GetConnectedMemoriesAsync(string memoryId, string userId, int depth = 1)
        {
            var relationships = await _relationshipRepository.GetBySourceAsync(memoryId);
            var connectedIds = relationships
                .Where(r => r.UserId == userId)
                .Select(r => r.TargetId)
                .ToList();

            var memories = new List<MemoryNode>();
            foreach (var id in connectedIds)
            {
                var memory = await _memoryRepository.GetByIdAsync(id);
                if (memory != null)
                    memories.Add(memory);
            }

            return memories;
        }

        public async Task<List<Relationship>> GetRelationshipsAsync(string memoryId, string userId)
        {
            var relationships = await _relationshipRepository.GetBySourceAsync(memoryId);
            return relationships.Where(r => r.UserId == userId).ToList();
        }

        public async Task<GraphAnalytics> GetGraphAnalyticsAsync(string userId)
        {
            var memories = await _memoryRepository.GetAllByUserAsync(userId);
            var relationships = await _relationshipRepository.GetByUserAsync(userId);

            var nodeCount = memories.Count;
            var edgeCount = relationships.Count;
            var avgDegree = nodeCount > 0 ? (2.0 * edgeCount) / nodeCount : 0;

            // Calculate clustering coefficient (simplified)
            var clusteringCoefficient = CalculateClusteringCoefficient(memories, relationships);

            // Calculate density
            var maxPossibleEdges = nodeCount * (nodeCount - 1) / 2;
            var density = maxPossibleEdges > 0 ? (double)edgeCount / maxPossibleEdges : 0;

            return new GraphAnalytics
            {
                NodeCount = nodeCount,
                EdgeCount = edgeCount,
                AverageDegree = avgDegree,
                ClusteringCoefficient = clusteringCoefficient,
                Density = density,
                CalculatedAt = DateTime.UtcNow
            };
        }

        public async Task<List<MemoryNode>> GetClusterAsync(string memoryId, string userId)
        {
            // Find nodes within a cluster (simplified community detection)
            var visited = new HashSet<string> { memoryId };
            var cluster = new List<MemoryNode>();
            var queue = new Queue<string> { memoryId };

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();
                var currentMemory = await _memoryRepository.GetByIdAsync(currentId);
                if (currentMemory != null)
                    cluster.Add(currentMemory);

                var relationships = await _relationshipRepository.GetBySourceAsync(currentId);
                foreach (var rel in relationships.Where(r => r.UserId == userId && !visited.Contains(r.TargetId)))
                {
                    visited.Add(rel.TargetId);
                    queue.Enqueue(rel.TargetId);
                }
            }

            return cluster;
        }

        public async Task<List<MemoryNode>> FindPathAsync(string sourceId, string targetId, string userId)
        {
            var path = await BreadthFirstSearch(sourceId, targetId, userId);
            return path;
        }

        public async Task<bool> DeleteRelationshipAsync(string relationshipId, string userId)
        {
            var relationship = await _relationshipRepository.GetByIdAsync(relationshipId);
            if (relationship?.UserId != userId)
                throw new UnauthorizedAccessException("Cannot delete relationship");

            await _relationshipRepository.DeleteAsync(relationshipId);
            return true;
        }

        private double CalculateClusteringCoefficient(List<MemoryNode> nodes, List<Relationship> relationships)
        {
            // Simplified clustering coefficient calculation
            if (nodes.Count < 3)
                return 0;

            var coefficients = new List<double>();
            foreach (var node in nodes)
            {
                var neighbors = relationships
                    .Where(r => r.SourceId == node.Id || r.TargetId == node.Id)
                    .Select(r => r.SourceId == node.Id ? r.TargetId : r.SourceId)
                    .Distinct()
                    .ToList();

                if (neighbors.Count >= 2)
                {
                    var possibleEdges = neighbors.Count * (neighbors.Count - 1) / 2;
                    var actualEdges = relationships
                        .Where(r => neighbors.Contains(r.SourceId) && neighbors.Contains(r.TargetId))
                        .Count();

                    coefficients.Add(possibleEdges > 0 ? (double)actualEdges / possibleEdges : 0);
                }
            }

            return coefficients.Any() ? coefficients.Average() : 0;
        }

        private async Task<List<MemoryNode>> BreadthFirstSearch(string sourceId, string targetId, string userId)
        {
            var visited = new HashSet<string> { sourceId };
            var queue = new Queue<(string, List<string>)> { (sourceId, new List<string> { sourceId }) };

            while (queue.Count > 0)
            {
                var (currentId, path) = queue.Dequeue();

                if (currentId == targetId)
                {
                    var memories = new List<MemoryNode>();
                    foreach (var id in path)
                    {
                        var memory = await _memoryRepository.GetByIdAsync(id);
                        if (memory != null)
                            memories.Add(memory);
                    }
                    return memories;
                }

                var relationships = await _relationshipRepository.GetBySourceAsync(currentId);
                foreach (var rel in relationships.Where(r => r.UserId == userId && !visited.Contains(r.TargetId)))
                {
                    visited.Add(rel.TargetId);
                    var newPath = new List<string>(path) { rel.TargetId };
                    queue.Enqueue((rel.TargetId, newPath));
                }
            }

            return new List<MemoryNode>();
        }
    }

    public class CreateRelationshipRequest
    {
        public string SourceId { get; set; }
        public string TargetId { get; set; }
        public string Type { get; set; }
        public double? Strength { get; set; }
    }

    public class GraphAnalytics
    {
        public int NodeCount { get; set; }
        public int EdgeCount { get; set; }
        public double AverageDegree { get; set; }
        public double ClusteringCoefficient { get; set; }
        public double Density { get; set; }
        public DateTime CalculatedAt { get; set; }
    }
}
