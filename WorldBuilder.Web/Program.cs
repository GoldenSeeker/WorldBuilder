using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WorldBuilder.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ----- Logging -----
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/worldbuilder-.log", rollingInterval: Serilog.RollingInterval.Day));

// ----- Database (SQLite) -----
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=worldbuilder.db";

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));

// ----- Users / Roles -----
builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
{
    opt.Password.RequiredLength = 6;
    opt.Password.RequireNonAlphanumeric = false;
    opt.User.RequireUniqueEmail = true;
})
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Account/Login";
    opt.AccessDeniedPath = "/Account/AccessDenied";
});

// ----- MVC -----
builder.Services.AddControllersWithViews();

// ----- Plugins point (later) -----
// builder.Services.AddPluginSupport();

var app = builder.Build();

// ----- Create DB + seed roles on startup -----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();                        // applies migrations
    await SeedRoles.EnsureRolesAsync(scope.ServiceProvider);
}

// ----- HTTP pipeline -----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();   // API controllers

app.Run();