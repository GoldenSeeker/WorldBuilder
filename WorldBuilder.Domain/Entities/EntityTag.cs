namespace WorldBuilder.Domain.Entities;

public class EntityTag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TagId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
}
