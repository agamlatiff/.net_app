using App.Api.Data;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

DefaultTypeMap.MatchNamesWithUnderscores = true;
builder.Services.AddSingleton<DBConnectionFactory>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/health/db", async (DBConnectionFactory db) =>
{
    await using var conn = db.CreateConnection();
    var categoryCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM categories;");

    return Results.Ok(new { status = "healthy", categoryCount});
});

app.Run();
