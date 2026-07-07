// Application Database Context
using Microsoft.EntityFrameworkCore;
using NeuraGraph.Models;

namespace NeuraGraph.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MemoryNode> Memories { get; set; }
        public DbSet<Relationship> Relationships { get; set; }
        public DbSet<Collaboration> Collaborations { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SyncLog> SyncLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Created).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Memory configuration
            modelBuilder.Entity<MemoryNode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Created).IsDescending();
                entity.HasIndex(e => e.Tags);
                entity.Property(e => e.Embedding).HasColumnType("vector(1536)");
                entity.HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
            });

            // Relationship configuration
            modelBuilder.Entity<Relationship>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.SourceId);
                entity.HasIndex(e => e.TargetId);
                entity.Property(e => e.Metadata).HasColumnType("jsonb");
            });

            // Collaboration configuration
            modelBuilder.Entity<Collaboration>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OwnerId);
                entity.HasIndex(e => e.CollaboratorId);
                entity.Property(e => e.Metadata).HasColumnType("jsonb");
            });

            // Audit Log configuration
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.Property(e => e.Changes).HasColumnType("jsonb");
            });

            // Sync Log configuration
            modelBuilder.Entity<SyncLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
            });
        }
    }
}
