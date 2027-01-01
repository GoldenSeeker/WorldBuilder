using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorldBuilder.Domain.Entities;
using WorldBuilder.Infrastructure.Characters;
using WorldBuilder.Infrastructure.Persistence;

namespace WorldBuilder.Web.Controllers;

[Authorize]
public class CharactersController : Controller
{
    private readonly CharacterService _svc;
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _users;
    public CharactersController(CharacterService svc, AppDbContext db, UserManager<AppUser> users)
    { _svc = svc; _db = db; _users = users; }

    public async Task<IActionResult> Index(Guid projectId, string? search)
    {
        ViewData["ProjectId"] = projectId;
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId);
        if (project == null) return NotFound();
        ViewData["ProjectName"] = project.Name;
        return View(await _svc.ListAsync(projectId, search));
    }

    [HttpGet]
    public IActionResult Create(Guid projectId)
    {
        ViewData["ProjectId"] = projectId;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid projectId, string name, CharacterType characterType, string? summary)
    {
        var user = await _users.GetUserAsync(User);
        await _svc.CreateAsync(projectId, name, characterType, summary, user!.Id);
        return RedirectToAction("Index", new { projectId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var c = await _svc.GetAsync(id);
        if (c == null) return NotFound();
        ViewData["ProjectId"] = c.ProjectId;
        return View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string name, CharacterType characterType, string? summary, string? description)
    {
        await _svc.UpdateAsync(id, name, characterType, summary, description);
        var c = await _svc.GetAsync(id);
        return RedirectToAction("Index", new { projectId = c!.ProjectId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid projectId)
    {
        await _svc.SoftDeleteAsync(id);
        return RedirectToAction("Index", new { projectId });
    }
}