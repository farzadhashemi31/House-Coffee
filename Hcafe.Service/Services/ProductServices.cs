using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ProductDtos;

namespace Hcafe.Service.Services;

public class ProductServices (IRepository<Product> _repository ) : IProductServices
{
    
    public async Task AddProductAsync(AddProductDto dto)
    {
        var entity = new Product
        {
            ImagePath = dto.ImagePath,
            PersianName = dto.PersianName,
            Price = dto.Price,
            EnglishName = dto.EnglishName,
            CategoryId = dto.CategoryId
            
        };
        
     await _repository.AddAsync(entity);
        
    }

    public async Task UpdateProductAsync(UpdateProductDto dto)
    {
        var entity = await _repository
            .GetByIdAsync(dto.Id);
        
        entity.PersianName = dto.PersianName;
        entity.Price = dto.Price;
        entity.ImagePath = dto.ImagePath;
        entity.EnglishName = dto.EnglishName;
        entity.CategoryId = dto.CategoryId;
       
       
        
        await _repository.UpdateAsync(entity);

    }

    public async Task DeleteProductAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        await _repository.DeleteAsync(entity);
        
    }

    public async Task<List<GetProductDto>> GetAllProductsAsync()
    {
        var entities = _repository.GetWithInclude(x=>x.Category);

        var res = entities.Select(x => new GetProductDto
        {
            Id = x.Id,
            EnglishName = x.EnglishName,
            PersianName = x.PersianName,
            Price = x.Price,
            ImagePath = x.ImagePath,
            CategoryName = x.Category.Name


        }).ToList();

        return  res;
    }

    public async Task<GetProductDto> GetProductByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        return new GetProductDto
        {
            Id = entity.Id,
            CategoryId = entity.CategoryId,
            EnglishName = entity.EnglishName,
            PersianName = entity.PersianName,
            Price = entity.Price,
            ImagePath = entity.ImagePath,
        };


    }

  
}