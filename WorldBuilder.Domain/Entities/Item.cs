namespace WorldBuilder.Domain.Entities;

public class Item : BaseEntity
{
    public string? ItemType { get; set; }
    public string? Rarity { get; set; }
    public Guid? OwnerCharacterId { get; set; }
}