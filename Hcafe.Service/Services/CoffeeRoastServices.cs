using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.CoffeeRoastDtos;

namespace Hcafe.Service.Services;

public class CoffeeRoastServices (IRepository<CoffeeRoast> _repository) : ICoffeeRoastServices
{
    public async Task AddCoffeeRoastAsync(CoffeeRoastDto dto)
    {
        var entity = new CoffeeRoast()
        {
            ProductId = dto.ProductId,
            ImagePath = dto.ImagePath,
            Describe = dto.Description
        };
        
        await _repository.AddAsync(entity);
    }

    public async Task DeleteCoffeeRoastAsync(CoffeeRoastDto dto)
    {
       var entity = await _repository.GetByIdAsync(dto.Id);
       
       await _repository.DeleteAsync(entity);
    }

    public async Task UpdateCoffeeRoastAsync(CoffeeRoastDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);
        entity.ImagePath = dto.ImagePath;
        entity.Describe = dto.Description;
        entity.ProductId = dto.ProductId;
        
        await _repository.UpdateAsync(entity);
    }

    public async Task<List<CoffeeRoastDto>> GetAllCoffeeRoastsAsync()
    {
       var entities = await _repository.GetAllAsync();

       var res = entities.Select(x => new CoffeeRoastDto
       {
           Description = x.Describe,
           ImagePath = x.ImagePath,
           ProductId = x.ProductId,
       }).ToList();
       
       return res;
    }

    // فقط این متد رو عوض کن:
    public async Task<CoffeeRoastDto> GetCoffeeRoastByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return null;

        return new CoffeeRoastDto
        {
            Id = entity.Id,               
            ProductId = entity.ProductId,
            Description = entity.Describe,
            ImagePath = entity.ImagePath
        };
    }

    public async Task<List<CoffeeRoastDto>> GetCoffeeRoastsByProductDetailIdAsync(int id)
    {
        var entities = _repository
            .GetWithInclude(x=>x.Product)
            .Where(x=>x.Product.Id == id);

        var res = entities.Select(x => new CoffeeRoastDto
        {
            Id = x.Id,
            Description = x.Describe,
            ImagePath = x.ImagePath,
            ProductId = x.Product.Id,
        }).ToList();
        
        return res;
    }

    public async Task<List<CoffeeRoastDto>> GetAllCoffeeRoastByProductIdAsync(int id)
    {
        var entities = await _repository.GetAllAsync();
           
        
        var res = entities.Where(x=>x.ProductId == id).Select(x => new CoffeeRoastDto
        {
           Description = x.Describe,
           ImagePath = x.ImagePath,
        }).ToList();

        return res;
    }
}