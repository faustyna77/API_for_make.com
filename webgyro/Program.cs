using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using webgyro.Data;
using webgyro.Models;

var builder = WebApplication.CreateBuilder(args);

// Konfiguracja bazy danych PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dodanie kontrolerów
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoint GET - pobieranie wszystkich danych z sensorów
app.MapGet("/sensordata", async (AppDbContext db) =>
{
    return await db.SensorData.ToListAsync();
});

// Endpoint POST - dodawanie nowych danych z sensora
app.MapPost("/sensordata", async (SensorData data, AppDbContext db) =>
{
    data.CreatedAt = DateTime.UtcNow;
    db.SensorData.Add(data);
    await db.SaveChangesAsync();
    return Results.Created($"/sensordata/{data.Id}", data);
});

app.Run();