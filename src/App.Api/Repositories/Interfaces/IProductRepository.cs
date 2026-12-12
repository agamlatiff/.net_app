using App.Shared.DTOs;

namespace App.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<ProductResponse>> GetPagedAsync(int page, int pageSize, int? categoryId, string? search);
    Task<ProductResponse?> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(CreateProductRequest request);
    Task<bool> UpdateAsync(int id, UpdateProductRequest request);
    Task<bool> DeleteAsync(int id);
}