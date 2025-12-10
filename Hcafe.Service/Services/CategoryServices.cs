using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.CategoryDtos;
using Hcafe.Service.Dtos.ProductDtos;

namespace Hcafe.Service.Services;

public class CategoryServices (IRepository<Category> _repository) : ICategoryServices
{
    public async Task AddCategoryAsync(CategoryDto dto)
    {
        var entity = new Category
        {
            Name = dto.Name,
            MenuId = dto.MenuId
            
        };

        await _repository
            .AddAsync(entity);
    }

    public async Task UpdateCategoryAsync(CategoryDto dto)
    {
        var entity = await _repository
            .GetByIdAsync(dto.Id);
        
        entity.Name = dto.Name;
        entity.MenuId = dto.MenuId;
        
        await _repository
            .UpdateAsync(entity);
        
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var entity = await _repository
            .GetByIdAsync(id);
        await _repository
            .DeleteAsync(entity);
    }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        var entities = await _repository.GetAllAsync();

        var res = entities.Select(x => new CategoryDto
        {
            Id = x.Id,
            Name = x.Name,
            MenuId = x.MenuId,
        }).ToList();
        
        return res;
    }

    public async Task<CategoryDto> GetCategoryByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        var dto = new CategoryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            MenuId = entity.MenuId,
        };
        
        return dto;
    }

    public async  Task<List<GetAllCategoryWithProductDto>> GetAllCategoriesWithProductAsync(int menuId)
    {
        var categoryWithProducts =  _repository
            .GetWithInclude(x => x.Products).Where(x=>x.MenuId == menuId);

        var res = categoryWithProducts
            .Select(q => new GetAllCategoryWithProductDto
                {
                    Name = q.Name,
                    ProductDtos = q.Products.Select(w => new GetProductDto
                      {
                       Id = w.Id,
                       EnglishName = w.EnglishName,
                       PersianName = w.PersianName,
                       ImagePath = w.ImagePath,
                       Price = w.Price,
                       CategoryName = w.Category.Name,
                
            }).ToList()
        }).ToList();

        return res;
    }

    public async Task<List<CategoryDto>> GetAllCategoryWithMenuIdAsync(int menuId)
    {
        var entities = await _repository.GetAllAsync();
        
        var res = entities
            .Where(x => x.MenuId == menuId)
            .Select(x => new CategoryDto
        {
            Id = x.Id,
            Name = x.Name,
        }).ToList();
        
        return res;
    }

    public async Task<List<CategoryDto>> GetAllCategoryNamesAsync()
    {
        var categoriesName = await _repository.GetAllAsync();
        
        var names = categoriesName
            .Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();
        
        return names;
    }
}