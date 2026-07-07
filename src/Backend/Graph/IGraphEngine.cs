// Graph service interface
namespace NeuraGraph.Graph
{
    public interface IGraphEngine
    {
        Task<IEnumerable<MemoryNode>> GetConnectedMemories(Guid memoryId);
        Task<IEnumerable<MemoryNode>> GetRelatedMemories(Guid memoryId, int depth = 2);
        Task CreateRelationship(Guid sourceId, Guid targetId, string type, double strength);
        Task UpdateRelationshipStrength(Guid sourceId, Guid targetId, double strength);
        Task<GraphStatistics> GetGraphStatistics();
    }

    public class GraphStatistics
    {
        public int NodeCount { get; set; }
        public int RelationshipCount { get; set; }
        public double AverageDegree { get; set; }
        public double DensityScore { get; set; }
    }
}
