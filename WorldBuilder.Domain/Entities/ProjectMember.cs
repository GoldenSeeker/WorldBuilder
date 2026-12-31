namespace WorldBuilder.Domain.Entities;

public class ProjectMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = "Viewer";   // Admin|Owner|Editor|Viewer|Restricted
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}