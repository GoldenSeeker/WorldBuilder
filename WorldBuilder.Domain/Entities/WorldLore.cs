namespace WorldBuilder.Domain.Entities;

public class WorldLore : BaseEntity
{
    public string? LoreCategory { get; set; }
    public string? Era { get; set; }
    public bool IsCanon { get; set; } = true;
}