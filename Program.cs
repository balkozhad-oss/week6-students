using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Week6;

var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--prepare-data").ToArray());
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<SchoolDb>(options => options.UseSqlite(
    builder.Configuration.GetConnectionString("School") ?? "Data Source=students.db"));
builder.Services.AddDbContext<AccountsDb>(options => options.UseSqlite(
    builder.Configuration.GetConnectionString("Accounts") ?? "Data Source=accounts.db"));
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AccountsDb>()
.AddClaimsPrincipalFactory<StudentClaimsFactory>();

var app = builder.Build();
if (args.Contains("--prepare-data"))
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    await services.GetRequiredService<SchoolDb>().Database.MigrateAsync();
    await services.GetRequiredService<AccountsDb>().Database.EnsureCreatedAsync();

    var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (string role in new[] { "Admin", "Student" })
    {
        if (!await roles.RoleExistsAsync(role))
            Check(await roles.CreateAsync(new IdentityRole(role)));
    }

    var email = builder.Configuration["WEEK7_ADMIN_EMAIL"];
    if (!string.IsNullOrWhiteSpace(email))
    {
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            var password = builder.Configuration["WEEK7_ADMIN_PASSWORD"];
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("WEEK7_ADMIN_PASSWORD is required for a new admin.");

            admin = new IdentityUser { UserName = email, Email = email };
            Check(await users.CreateAsync(admin, password));
        }
        else if (!await users.IsInRoleAsync(admin, "Admin"))
        {
            var password = builder.Configuration["WEEK7_ADMIN_PASSWORD"];
            if (string.IsNullOrWhiteSpace(password) || !await users.CheckPasswordAsync(admin, password))
                throw new InvalidOperationException("The existing account password is required.");
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
            Check(await users.AddToRoleAsync(admin, "Admin"));
    }
    return;
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Students}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();

static void Check(IdentityResult result)
{
    if (!result.Succeeded)
        throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
}

public class AccountsDb(DbContextOptions<AccountsDb> options)
    : IdentityDbContext<IdentityUser>(options) { }

public class HomeController(ILogger<HomeController> logger, IConfiguration config) : Controller
{
    [Route("Home/Error")]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }

    [HttpGet("/diagnostics/smoke-error")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public IActionResult SmokeError()
    {
        if (!config.GetValue<bool>("SmokeTest:EnableError"))
            return NotFound();

        logger.LogWarning("Configured error-handling smoke test requested.");
        throw new InvalidOperationException("Configured smoke-test failure.");
    }
}
