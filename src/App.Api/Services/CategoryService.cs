using App.Api.Repositories.Interfaces;
using App.Shared.DTOs;

namespace App.Api.Services;

public class CategoryService(ICategoryRepository categoryRepo)
{
    public Task<IReadOnlyList<CategoryResponse>> GetAllAsync() => categoryRepo.GetAllAsync();
    public Task<CategoryResponse?> GetByIdAsync(int id) => categoryRepo.GetByIdAsync(id);
    public Task<CategoryResponse> CreateAsync(CreateCategoryRequest request) => categoryRepo.CreateAsync(request);
    public Task<bool> UpdateAsync(int id, UpdateCategoryRequest request) => categoryRepo.UpdateAsync(id, request);
    public Task<bool> DeleteAsync(int id) => categoryRepo.DeleteAsync(id);
}