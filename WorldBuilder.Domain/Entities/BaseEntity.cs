namespace WorldBuilder.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Description { get; set; }

    // Soft delete — we never really delete data
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }

    // Concurrency token — stops two users overwriting each other
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Provenance (for import + future AI)
    public string Source { get; set; } = "Manual";        // Manual | Import | AiSuggestion
    public double? Confidence { get; set; }

    // User-defined fields, stored as JSON text
    public string? CustomFieldsJson { get; set; }
}