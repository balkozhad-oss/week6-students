using Microsoft.EntityFrameworkCore;
using Week6;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SchoolDb>(options => options.UseSqlite("Data Source=students.db"));
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Students}/{action=Index}/{id?}");
app.Run();
