namespace WorldBuilder.Domain.Entities;

public enum PlotType { Arc, Beat, Scene }

public class Plot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public PlotType PlotType { get; set; } = PlotType.Scene;
    public Guid? ParentPlotId { get; set; }
    public int OrderIndex { get; set; }
    public string? Summary { get; set; }
    public string? Status { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}