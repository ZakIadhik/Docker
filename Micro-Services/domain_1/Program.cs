using MongoDB.Bson;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

var mongoConnectionString = builder.Configuration["MONGO_CONNECTION_STRING"] ?? "mongodb://localhost:27017";
var mongoDatabaseName = builder.Configuration["MONGO_DATABASE"] ?? "domain1_db";

builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConnectionString));
builder.Services.AddSingleton(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IMongoClient>();
    return client.GetDatabase(mongoDatabaseName);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/domain1/health", (IMongoDatabase db) => Results.Ok(new { status = "ok", db = db.DatabaseNamespace.DatabaseName }));

app.Run();
