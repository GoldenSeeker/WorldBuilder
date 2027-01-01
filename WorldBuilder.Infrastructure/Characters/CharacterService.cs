using Microsoft.EntityFrameworkCore;
using WorldBuilder.Domain.Entities;
using WorldBuilder.Infrastructure.Persistence;

namespace WorldBuilder.Infrastructure.Characters;

public class CharacterService
{
    private readonly AppDbContext _db;
    public CharacterService(AppDbContext db) => _db = db;

    public Task<List<Character>> ListAsync(Guid projectId, string? search = null) =>
        _db.Characters
           .Where(c => c.ProjectId == projectId)
           .Where(c => search == null || c.Name.Contains(search) || (c.Summary != null && c.Summary.Contains(search)))
           .OrderBy(c => c.Name)
           .ToListAsync();

    public Task<Character?> GetAsync(Guid id) => _db.Characters.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Character> CreateAsync(Guid projectId, string name, CharacterType type, string? summary, string userId)
    {
        var c = new Character
        {
            ProjectId = projectId, Name = name, CharacterType = type,
            Summary = summary, CreatedByUserId = userId, Source = "Manual"
        };
        _db.Characters.Add(c);
        await _db.SaveChangesAsync();
        return c;
    }

    public async Task UpdateAsync(Guid id, string name, CharacterType type, string? summary, string? description)
    {
        var c = await _db.Characters.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new InvalidOperationException("Character not found");
        c.Name = name; c.CharacterType = type; c.Summary = summary;
        c.Description = description; c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var c = await _db.Characters.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return;
        c.IsDeleted = true; c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}