// AI service interface
namespace NeuraGraph.AI
{
    public interface IAIEngine
    {
        Task<string> GenerateResponse(string prompt, IEnumerable<MemoryNode> context);
        Task<float[]> GenerateEmbedding(string text);
        Task<string> SummarizeContent(string content);
        Task<double> AnalyzeSentiment(string text);
        Task<string[]> ExtractKeywords(string text);
    }
}
