using Microsoft.EntityFrameworkCore;
using Pessoas.Application.Interfaces;
using Pessoas.Application.Services;
using Pessoas.Domain.Interfaces;
using Pessoas.Infrastructure.Persistence;
using Pessoas.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Context (Defaulting to SQLite or SQL Server based on configuration, SQLite for local ease)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=pessoas.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Dependency Injection for Repository and Services (SOLID - Dependency Inversion Principle)
builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<IPessoaService, PessoaService>();

var app = builder.Build();

// Auto-migrate database on startup for local development / testing
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pessoas}/{action=Index}/{id?}");

app.MapControllers(); // For API REST controllers

app.Run();
