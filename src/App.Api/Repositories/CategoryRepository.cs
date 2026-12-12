using App.Api.Data;
using App.Api.Repositories.Interfaces;
using App.Shared.DTOs;
using Dapper;

namespace App.Api.Repositories;

public class CategoryRepository(DBConnectionFactory db) : ICategoryRepository
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync()
    {
        await using var conn = db.CreateConnection();
        const string sql = "SELECT id, name, description FROM categories ORDER BY name;";
        return [.. await conn.QueryAsync<CategoryResponse>(sql)];
    }

    public async Task<CategoryResponse?> GetByIdAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = "SELECT id, name, description FROM categories WHERE id = @Id;";
        return await conn.QueryFirstOrDefaultAsync<CategoryResponse>(sql, new { Id = id });
    }

    public async Task<bool> ExistsAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = "SELECT EXISTS(SELECT 1 FROM categories WHERE id = @Id);";
        return await conn.ExecuteScalarAsync<bool>(sql, new { Id = id });
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            INSERT INTO categories (name, description)
            VALUES (@Name, @Description)
            RETURNING id, name, description;
            """;
        return await conn.QuerySingleAsync<CategoryResponse>(sql, request);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            UPDATE categories
            SET name = @Name, description = @Description
            WHERE id = @Id;
            """;
        var affected = await conn.ExecuteAsync(sql, new { Id = id, request.Name, request.Description });
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = "DELETE FROM categories WHERE id = @Id;";
        var affected = await conn.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
