// PostgreSQL Repositories Implementation
using NeuraGraph.Data;
using NeuraGraph.Models;
using Microsoft.EntityFrameworkCore;

namespace NeuraGraph.Repositories
{
    public class MemoryRepository : IMemoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MemoryRepository> _logger;

        public MemoryRepository(ApplicationDbContext context, ILogger<MemoryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<MemoryNode> GetByIdAsync(string id)
        {
            return await _context.Memories.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MemoryNode>> GetAllByUserAsync(string userId)
        {
            return await _context.Memories
                .Where(m => m.UserId == userId && m.Deleted == null)
                .OrderByDescending(m => m.Updated)
                .ToListAsync();
        }

        public async Task<List<MemoryNode>> GetRecentAsync(string userId, int limit)
        {
            return await _context.Memories
                .Where(m => m.UserId == userId && m.Deleted == null)
                .OrderByDescending(m => m.Created)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<MemoryNode>> SearchAsync(MemorySearchQuery query, string userId)
        {
            var queryable = _context.Memories
                .Where(m => m.UserId == userId && m.Deleted == null);

            if (!string.IsNullOrEmpty(query.Query))
            {
                queryable = queryable.Where(m =>
                    m.Title.Contains(query.Query) ||
                    m.Summary.Contains(query.Query));
            }

            if (query.Tags != null && query.Tags.Any())
            {
                queryable = queryable.Where(m =>
                    m.Tags.Any(t => query.Tags.Contains(t)));
            }

            if (!string.IsNullOrEmpty(query.Category))
            {
                queryable = queryable.Where(m => m.Category == query.Category);
            }

            return await queryable
                .OrderByDescending(m => m.Updated)
                .Skip(query.Offset)
                .Take(query.Limit)
                .ToListAsync();
        }

        public async Task AddAsync(MemoryNode memory)
        {
            _context.Memories.Add(memory);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MemoryNode memory)
        {
            memory.Updated = DateTime.UtcNow;
            _context.Memories.Update(memory);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var memory = await GetByIdAsync(id);
            if (memory != null)
            {
                memory.Deleted = DateTime.UtcNow;
                await UpdateAsync(memory);
            }
        }
    }

    public class RelationshipRepository : IRelationshipRepository
    {
        private readonly ApplicationDbContext _context;

        public RelationshipRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Relationship> GetByIdAsync(string id)
        {
            return await _context.Relationships.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Relationship>> GetBySourceAsync(string sourceId)
        {
            return await _context.Relationships
                .Where(r => r.SourceId == sourceId)
                .ToListAsync();
        }

        public async Task<List<Relationship>> GetByTargetAsync(string targetId)
        {
            return await _context.Relationships
                .Where(r => r.TargetId == targetId)
                .ToListAsync();
        }

        public async Task<List<Relationship>> GetByUserAsync(string userId)
        {
            return await _context.Relationships
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(Relationship relationship)
        {
            _context.Relationships.Add(relationship);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Relationship relationship)
        {
            _context.Relationships.Update(relationship);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var relationship = await GetByIdAsync(id);
            if (relationship != null)
            {
                _context.Relationships.Remove(relationship);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByIdAsync(string id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var user = await GetByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
