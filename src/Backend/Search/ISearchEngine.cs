// Search service interface
namespace NeuraGraph.Search
{
    public interface ISearchEngine
    {
        Task<IEnumerable<MemoryNode>> FullTextSearch(string query);
        Task<IEnumerable<MemoryNode>> SemanticSearch(string query, int limit = 10);
        Task<IEnumerable<MemoryNode>> FilteredSearch(SearchFilters filters);
        Task IndexMemory(MemoryNode memory);
        Task UpdateIndex(MemoryNode memory);
        Task RemoveFromIndex(Guid memoryId);
    }

    public class SearchFilters
    {
        public string Category { get; set; }
        public string[] Tags { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string[] People { get; set; }
        public string Location { get; set; }
        public string SortBy { get; set; } = "relevance";
        public int Limit { get; set; } = 20;
    }
}
