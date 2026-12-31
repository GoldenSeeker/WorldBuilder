namespace WorldBuilder.Domain.Entities;

public class Relationship
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }

    public string SourceEntityType { get; set; } = string.Empty;  // "Character"
    public Guid SourceEntityId { get; set; }

    public string TargetEntityType { get; set; } = string.Empty;
    public Guid TargetEntityId { get; set; }

    public string RelationType { get; set; } = string.Empty;      // "mentor", "ally", "parent"
    public string? Label { get; set; }
    public int Strength { get; set; } = 3;                        // 1..5
    public string? Status { get; set; }
    public string? Notes { get; set; }
    public bool IsBidirectional { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}