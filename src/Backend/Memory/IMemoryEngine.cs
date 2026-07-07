// Memory service interface
namespace NeuraGraph.Memory
{
    public interface IMemoryEngine
    {
        Task<MemoryNode> CreateMemory(CreateMemoryRequest request);
        Task<MemoryNode> GetMemory(Guid id);
        Task<IEnumerable<MemoryNode>> QueryMemories(MemoryQuery query);
        Task UpdateMemory(Guid id, UpdateMemoryRequest request);
        Task DeleteMemory(Guid id);
        Task<IEnumerable<MemoryNode>> SearchByContent(string query, int limit = 10);
    }

    public class CreateMemoryRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public string[] Tags { get; set; }
    }

    public class UpdateMemoryRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string[] Tags { get; set; }
    }

    public class MemoryQuery
    {
        public string Category { get; set; }
        public string[] Tags { get; set; }
        public double MinImportance { get; set; }
        public int Limit { get; set; } = 20;
    }
}
