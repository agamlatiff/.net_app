using App.Api.Repositories.Interfaces;
using App.Shared.DTOs;

namespace App.Api.Services;

public class ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo)
{
    public Task<PagedResult<ProductResponse>> GetPagedAsync(
        int page = 1, int pageSize = 10, int? categoryId = null, string? search = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        return productRepo.GetPagedAsync(page, pageSize, categoryId, search);
    }

    public Task<ProductResponse?> GetByIdAsync(int id) => productRepo.GetByIdAsync(id);

    public async Task<ProductResponse?> CreateAsync(CreateProductRequest request)
    {
        if (!await categoryRepo.ExistsAsync(request.CategoryId))
            return null;

        return await productRepo.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductRequest request)
    {
        if (!await categoryRepo.ExistsAsync(request.CategoryId))
            return false;

        return await productRepo.UpdateAsync(id, request);
    }

    public Task<bool> DeleteAsync(int id) => productRepo.DeleteAsync(id);
}