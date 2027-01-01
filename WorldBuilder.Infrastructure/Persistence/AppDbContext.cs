using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorldBuilder.Domain.Entities;

namespace WorldBuilder.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Rank> Ranks => Set<Rank>();
    public DbSet<Ability> Abilities => Set<Ability>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Faction> Factions => Set<Faction>();
    public DbSet<WorldInfo> WorldInfos => Set<WorldInfo>();
    public DbSet<WorldLore> WorldLores => Set<WorldLore>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();
    public DbSet<Plot> Plots => Set<Plot>();
    public DbSet<Relationship> Relationships => Set<Relationship>();
    public DbSet<RelationTypeDefinition> RelationTypeDefinitions => Set<RelationTypeDefinition>();
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<EntityTag> EntityTags => Set<EntityTag>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<CustomFieldDefinition> CustomFieldDefinitions => Set<CustomFieldDefinition>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Guid PKs everywhere
        b.Entity<Project>().HasKey(x => x.Id);
        b.Entity<Character>().HasKey(x => x.Id);
        b.Entity<Location>().HasKey(x => x.Id);
        b.Entity<Rank>().HasKey(x => x.Id);
        b.Entity<Ability>().HasKey(x => x.Id);
        b.Entity<Item>().HasKey(x => x.Id);
        b.Entity<Faction>().HasKey(x => x.Id);
        b.Entity<WorldInfo>().HasKey(x => x.Id);
        b.Entity<WorldLore>().HasKey(x => x.Id);
        b.Entity<TimelineEvent>().HasKey(x => x.Id);
        b.Entity<Plot>().HasKey(x => x.Id);
        b.Entity<Relationship>().HasKey(x => x.Id);
        b.Entity<RelationTypeDefinition>().HasKey(x => x.Id);
        b.Entity<MediaAsset>().HasKey(x => x.Id);
        b.Entity<Tag>().HasKey(x => x.Id);
        b.Entity<EntityTag>().HasKey(x => x.Id);
        b.Entity<Note>().HasKey(x => x.Id);
        b.Entity<CustomFieldDefinition>().HasKey(x => x.Id);
        b.Entity<ProjectMember>().HasKey(x => x.Id);

        // Indexes for common lookups
        b.Entity<ProjectMember>().HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique();
        b.Entity<ProjectMember>().HasIndex(x => x.UserId);
        b.Entity<Relationship>().HasIndex(x => new { x.ProjectId, x.SourceEntityType, x.SourceEntityId });
        b.Entity<Relationship>().HasIndex(x => new { x.ProjectId, x.TargetEntityType, x.TargetEntityId });
        b.Entity<EntityTag>().HasIndex(x => new { x.EntityType, x.EntityId });
        b.Entity<CustomFieldDefinition>().HasIndex(x => new { x.ProjectId, x.EntityType });

        // Global soft-delete filter for entity types that use it
        b.Entity<Character>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Location>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Rank>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Ability>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Item>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Faction>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<WorldInfo>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<WorldLore>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<TimelineEvent>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Plot>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Project>().HasQueryFilter(x => !x.IsDeleted);

        // SQLite has no native rowversion — store as blob, EF manages it
        foreach (var et in b.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(et.ClrType))
            {
                b.Entity(et.ClrType).Property(nameof(BaseEntity.RowVersion)).IsConcurrencyToken();
            }
        }
    }
}