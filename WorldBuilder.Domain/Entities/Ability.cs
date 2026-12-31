namespace WorldBuilder.Domain.Entities;

public class Ability : BaseEntity
{
    public string? AbilityType { get; set; }
    public string? PowerLevel { get; set; }
    public string? CostText { get; set; }
    public Guid? RankRequiredId { get; set; }
}