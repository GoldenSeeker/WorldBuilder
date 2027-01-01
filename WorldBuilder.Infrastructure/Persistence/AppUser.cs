using Microsoft.AspNetCore.Identity;

namespace WorldBuilder.Infrastructure.Persistence;

public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}