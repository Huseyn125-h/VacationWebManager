using Microsoft.EntityFrameworkCore;
using VacationWebManager.Models;
using VacationWebManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// BAZA BAĞLANTISI (Mütləq burada olmalıdır)
builder.Services.AddDbContext<VeriBaglami>(options =>
    options.UseSqlite("Data Source=meznuniyyet.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
