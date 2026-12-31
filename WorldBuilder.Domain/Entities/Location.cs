namespace WorldBuilder.Domain.Entities;

public enum LocationType { World, Continent, Island, Region, City, Building, Other }

public class Location : BaseEntity
{
    public LocationType LocationType { get; set; } = LocationType.City;
    public Guid? ParentLocationId { get; set; }   // parent in the tree
    public string? CoordinatesJson { get; set; }  // {"mapImageId":"...","x":0.42,"y":0.61}
}