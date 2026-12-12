using GameHub.Core.Interfaces;
using GameHub.Infrastructure.Data;
using GameHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection before starting GameHub.");

builder.Services.AddDbContext<GameHubDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    app = "GameHub EF Core practice API",
    purpose = "relationships, querying, tracking, transactions, concurrency and performance"
}));

app.MapControllers();
app.Run();
