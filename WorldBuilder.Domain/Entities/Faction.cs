namespace WorldBuilder.Domain.Entities;

public class Faction : BaseEntity
{
    public string? FactionType { get; set; }
    public Guid? LeaderCharacterId { get; set; }
}