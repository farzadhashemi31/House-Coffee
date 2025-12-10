using HCafe.Data.Entities;
using Hcafe.Service.Dtos.CategoryDtos;

namespace Hcafe.Service.Contraxts;

public interface ICategoryServices
{
    Task AddCategoryAsync(CategoryDto dto);
    Task UpdateCategoryAsync(CategoryDto dto);
    Task DeleteCategoryAsync(int id);
    Task<List<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto> GetCategoryByIdAsync(int id);
   Task< List<GetAllCategoryWithProductDto>> GetAllCategoriesWithProductAsync(int menuId);
    Task<List<CategoryDto>> GetAllCategoryWithMenuIdAsync(int menuId);
    Task<List<CategoryDto>> GetAllCategoryNamesAsync();
}