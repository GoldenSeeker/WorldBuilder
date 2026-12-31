namespace WorldBuilder.Domain.Entities;

public class Rank : BaseEntity
{
    public int OrderIndex { get; set; }           // 1 = lowest, higher = stronger
    public string? Tier { get; set; }
    public string? RequirementsText { get; set; }
}