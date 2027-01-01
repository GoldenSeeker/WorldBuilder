using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldBuilder.Domain.Entities;
using WorldBuilder.Infrastructure.Persistence;

namespace WorldBuilder.Web.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _users;

    public ProjectsController(AppDbContext db, UserManager<AppUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var me = await _users.GetUserAsync(User);
        var projects = await _db.Projects
            .Where(p => p.OwnerUserId == me!.Id ||
                        _db.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == me.Id))
            .OrderByDescending(p => p.UpdatedAt)
            .ToListAsync();
        return View(projects);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? description)
    {
        var me = await _users.GetUserAsync(User);
        var project = new Project
        {
            Name = name,
            Description = description,
            OwnerUserId = me!.Id
        };
        _db.Projects.Add(project);

        // Also make the creator the Owner member (so the Index query finds it)
        _db.ProjectMembers.Add(new ProjectMember
        {
            ProjectId = project.Id,
            UserId = me.Id,
            Role = "Owner"
        });

        await _db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = project.Id });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project == null) return NotFound();
        return View(project);
    }
}