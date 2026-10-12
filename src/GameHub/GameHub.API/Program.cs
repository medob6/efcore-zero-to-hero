using GameHub.Core.Interfaces;
using GameHub.Infrastructure.Data;
using GameHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<GameHubDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    app = "GameHub EF Core practice API",
    purpose = "relationships, querying, tracking, transactions, concurrency and performance"
}));

app.MapControllers();
app.Run();
