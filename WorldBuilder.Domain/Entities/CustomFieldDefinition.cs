namespace WorldBuilder.Domain.Entities;

public class CustomFieldDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string FieldKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string FieldType { get; set; } = "Text";   // Text|Number|Date|Bool|Select|MultiSelect|Url
    public string? OptionsJson { get; set; }
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public int OrderIndex { get; set; }
}