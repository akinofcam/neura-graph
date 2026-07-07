// Repository Interfaces
using NeuraGraph.Models;

namespace NeuraGraph.Repositories
{
    public interface IMemoryRepository
    {
        Task<MemoryNode> GetByIdAsync(string id);
        Task<List<MemoryNode>> GetAllByUserAsync(string userId);
        Task<List<MemoryNode>> GetRecentAsync(string userId, int limit);
        Task<List<MemoryNode>> SearchAsync(MemorySearchQuery query, string userId);
        Task AddAsync(MemoryNode memory);
        Task UpdateAsync(MemoryNode memory);
        Task DeleteAsync(string id);
    }

    public interface IRelationshipRepository
    {
        Task<Relationship> GetByIdAsync(string id);
        Task<List<Relationship>> GetBySourceAsync(string sourceId);
        Task<List<Relationship>> GetByTargetAsync(string targetId);
        Task<List<Relationship>> GetByUserAsync(string userId);
        Task AddAsync(Relationship relationship);
        Task UpdateAsync(Relationship relationship);
        Task DeleteAsync(string id);
    }

    public interface IUserRepository
    {
        Task<User> GetByIdAsync(string id);
        Task<User> GetByEmailAsync(string email);
        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(string id);
    }

    public interface ISearchRepository
    {
        Task<List<SearchResult>> FullTextSearchAsync(string query, string userId, int limit);
        Task<List<SearchResult>> AdvancedSearchAsync(AdvancedSearchFilter filter, string userId);
        Task IndexAsync(MemoryNode memory);
        Task UpdateIndexAsync(MemoryNode memory);
        Task RemoveFromIndexAsync(string memoryId);
    }

    public interface ICollaborationRepository
    {
        Task<Collaboration> GetByIdAsync(string id);
        Task<List<Collaboration>> GetByOwnerAsync(string ownerId);
        Task<List<Collaboration>> GetByCollaboratorAsync(string collaboratorId);
        Task AddAsync(Collaboration collaboration);
        Task UpdateAsync(Collaboration collaboration);
        Task DeleteAsync(string id);
    }

    public interface IAuditLogRepository
    {
        Task<AuditLog> GetByIdAsync(string id);
        Task<List<AuditLog>> GetByUserAsync(string userId);
        Task<List<AuditLog>> GetByResourceAsync(string resourceId);
        Task AddAsync(AuditLog log);
        Task<List<AuditLog>> GetRecentAsync(int limit);
    }

    public interface ISyncLogRepository
    {
        Task<SyncLog> GetByIdAsync(string id);
        Task<List<SyncLog>> GetByUserAsync(string userId);
        Task<List<SyncLog>> GetFailedAsync();
        Task AddAsync(SyncLog log);
        Task UpdateAsync(SyncLog log);
    }
}
