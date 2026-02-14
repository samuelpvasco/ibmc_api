using Microsoft.EntityFrameworkCore;
using IBMC_api.Data;
using IBMC_api.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevPolicy", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("DevPolicy");

app.MapGet("/events", async (AppDbContext db) =>
{
    var events = await db.Events.OrderBy(e => e.Date).ThenBy(e => e.Time).ToListAsync();

    var hoje = DateOnly.FromDateTime(DateTime.Now);

    var featured = events.FirstOrDefault(e => e.Date >= hoje);

    var result = events
        .Select(e => new EventDto
        {
            Id          = e.Id,
            Title       = e.Title,
            Date        = e.Date,
            Time        = e.Time,
            Location    = e.Location,
            Description = e.Description,
            Category    = e.Category,
            Featured    = featured != null && e.Id == featured.Id
        })
        .OrderBy(e => e.Featured ? 0 : 1)  // 👈 featured sempre primeiro
        .ThenBy(e => e.Date)               // 👈 restante em ordem de data
        .ThenBy(e => e.Time);

    return Results.Ok(result);
});

app.Run();