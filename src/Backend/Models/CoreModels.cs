// Core Models
namespace NeuraGraph.Models
{
    public class MemoryNode
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Summary { get; set; }
        public float[] Embedding { get; set; }
        public double ImportanceScore { get; set; }
        public string Sentiment { get; set; }
        public string Location { get; set; }
        public List<string> People { get; set; } = new();
        public List<string> Projects { get; set; } = new();
        public string Category { get; set; }
        public List<string> Tags { get; set; } = new();
        public double Confidence { get; set; }
        public int TokenCount { get; set; }
        public string Language { get; set; }
        public bool IsEncrypted { get; set; }
        public string SyncStatus { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public DateTime? Deleted { get; set; }
    }

    public class Relationship
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string SourceId { get; set; }
        public string TargetId { get; set; }
        public string Type { get; set; }
        public double Strength { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
        public DateTime Created { get; set; }
    }

    public class User
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string PasswordHash { get; set; }
        public string PublicKey { get; set; }
        public DateTime Created { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Collaboration
    {
        public string Id { get; set; }
        public string OwnerId { get; set; }
        public string CollaboratorId { get; set; }
        public List<string> SharedMemoryIds { get; set; }
        public string Permission { get; set; }
        public DateTime Created { get; set; }
    }

    public class SyncLog
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string ResourceId { get; set; }
        public string Operation { get; set; }
        public DateTime Timestamp { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class AuditLog
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Action { get; set; }
        public string ResourceType { get; set; }
        public string ResourceId { get; set; }
        public Dictionary<string, object> Changes { get; set; }
        public DateTime Timestamp { get; set; }
        public string IpAddress { get; set; }
    }
}
