using App.Api.Data;
using Dapper;
using App.Api.Repositories;
using App.Api.Repositories.Interfaces;
using App.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

DefaultTypeMap.MatchNamesWithUnderscores = true;
builder.Services.AddSingleton<DBConnectionFactory>();

// Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Services
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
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
