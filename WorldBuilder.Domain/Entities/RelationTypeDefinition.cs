namespace WorldBuilder.Domain.Entities;

public class RelationTypeDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? InverseKey { get; set; }
    public bool IsSymmetric { get; set; }
    public string? Color { get; set; }
}