using Microsoft.AspNetCore.Mvc;
using Npgsql;
using StackExchange.Redis;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var dbConnectionString = builder.Configuration["DB_CONNECTION_STRING"];
var redisConnectionString = builder.Configuration["REDIS_CONNECTION_STRING"] ?? "localhost:6379";
var cacheTtlSeconds = int.TryParse(builder.Configuration["CACHE_TTL_SECONDS"], out var ttl) ? ttl : 60;

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(redisConnectionString));

builder.Services.AddSingleton(_ => new NpgsqlDataSourceBuilder(dbConnectionString).Build());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/domain2/items/{id:int}", async (
    int id,
    IConnectionMultiplexer redis,
    NpgsqlDataSource dataSource) =>
{
    var db = redis.GetDatabase();
    var cacheKey = $"item:{id}";

    var cached = await db.StringGetAsync(cacheKey);
    if (cached.HasValue)
    {
        var fromCache = JsonSerializer.Deserialize<ItemDto>(cached!);
        return Results.Ok(new { source = "cache", data = fromCache });
    }

    await using var conn = await dataSource.OpenConnectionAsync();
    await using var cmd = new NpgsqlCommand("SELECT id, name FROM items WHERE id = @id", conn);
    cmd.Parameters.AddWithValue("id", id);

    await using var reader = await cmd.ExecuteReaderAsync();
    if (!await reader.ReadAsync())
    {
        return Results.NotFound();
    }

    var item = new ItemDto
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1)
    };

    var json = JsonSerializer.Serialize(item);
    await db.StringSetAsync(cacheKey, json, TimeSpan.FromSeconds(cacheTtlSeconds));

    return Results.Ok(new { source = "db", data = item });
});

app.MapGet("/domain2/health", () => Results.Ok(new { status = "ok" }));

app.Run();

record ItemDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
