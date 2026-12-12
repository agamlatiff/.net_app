using App.Api.Data;
using App.Api.Repositories.Interfaces;
using App.Shared.DTOs;
using Dapper;

namespace App.Api.Repositories;

public class ProductRepository(DBConnectionFactory db) : IProductRepository
{
    public async Task<PagedResult<ProductResponse>> GetPagedAsync(
        int page, int pageSize, int? categoryId, string? search)
    {
        var offset = (page - 1) * pageSize;
        var searchPattern = string.IsNullOrWhiteSpace(search) ? null : $"%{search.Trim()}%";

        await using var conn = db.CreateConnection();

        const string whereSql = """
            WHERE (@CategoryId IS NULL OR p.category_id = @CategoryId)
              AND (@Search IS NULL OR p.name ILIKE @Search OR p.description ILIKE @Search)
            """;

        var countSql = $"SELECT COUNT(*) FROM products p {whereSql};";
        var dataSql = $"""
            SELECT p.id, p.name, p.description, p.price, p.stock,
                   p.category_id, c.name AS category_name,
                   p.created_at, p.updated_at
            FROM products p
            JOIN categories c ON c.id = p.category_id
            {whereSql}
            ORDER BY p.created_at DESC
            LIMIT @PageSize OFFSET @Offset;
            """;

        var param = new { CategoryId = categoryId, Search = searchPattern, PageSize = pageSize, Offset = offset };
        var totalCount = await conn.ExecuteScalarAsync<int>(countSql, param);
        var items = (await conn.QueryAsync<ProductResponse>(dataSql, param)).ToList();

        return new PagedResult<ProductResponse>(items, page, pageSize, totalCount);
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT p.id, p.name, p.description, p.price, p.stock,
                   p.category_id, c.name AS category_name,
                   p.created_at, p.updated_at
            FROM products p
            JOIN categories c ON c.id = p.category_id
            WHERE p.id = @Id;
            """;
        return await conn.QueryFirstOrDefaultAsync<ProductResponse>(sql, new { Id = id });
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            INSERT INTO products (name, description, price, stock, category_id)
            VALUES (@Name, @Description, @Price, @Stock, @CategoryId)
            RETURNING id;
            """;
        var newId = await conn.ExecuteScalarAsync<int>(sql, request);
        return (await GetByIdAsync(newId))!;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductRequest request)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            UPDATE products
            SET name = @Name,
                description = @Description,
                price = @Price,
                stock = @Stock,
                category_id = @CategoryId,
                updated_at = NOW()
            WHERE id = @Id;
            """;
        var affected = await conn.ExecuteAsync(sql, new
        {
            Id = id,
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.CategoryId
        });
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = "DELETE FROM products WHERE id = @Id;";
        var affected = await conn.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}