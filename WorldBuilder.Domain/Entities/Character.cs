namespace WorldBuilder.Domain.Entities;

public enum CharacterType { Main, Lead, Side, Villain, Extra }

public class Character : BaseEntity
{
    public CharacterType CharacterType { get; set; } = CharacterType.Side;
    public string? Age { get; set; }
    public string? Gender { get; set; }
    public string? Status { get; set; }
    public Guid? RankId { get; set; }      // cultivation rank
    public Guid? FactionId { get; set; }
}