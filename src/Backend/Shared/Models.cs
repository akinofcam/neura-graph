// Memory node representation
namespace NeuraGraph.Shared.Models
{
    public class MemoryNode
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Summary { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public float[] Embedding { get; set; }
        public double ImportanceScore { get; set; }
        public string Sentiment { get; set; }
        public string Location { get; set; }
        public string[] People { get; set; }
        public string[] Projects { get; set; }
        public string Category { get; set; }
        public string[] Tags { get; set; }
        public double Confidence { get; set; }
        public int TokenCount { get; set; }
        public string Language { get; set; }
    }

    public class Relationship
    {
        public Guid Id { get; set; }
        public Guid SourceId { get; set; }
        public Guid TargetId { get; set; }
        public string Type { get; set; } // CONNECTED_TO, RELATED_TO, REFERENCES
        public double Strength { get; set; }
    }
}
