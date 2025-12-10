using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ArtificialAdditiveDto;
using Hcafe.Service.Dtos.NaturalAdditiveDto;

namespace Hcafe.Service.Services;

public class NaturalAdditiveService (IRepository<NaturalAdditive> _repository) : INaturalAdditiveService
{
     public async Task AddNaturalAdditiveAsync(NaturalAdditiveDto dto)
    {
        var entity = new NaturalAdditive
        {
            Name = dto.Name,
            Price = dto.Price,
            ProductId = dto.ProductId,
        };
        
        await _repository.AddAsync(entity);
    }

    public async Task DeleteNaturalAdditiveAsync(NaturalAdditiveDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);
        
        await _repository.DeleteAsync(entity);
    }
    public async Task DeleteNaturalAdditiveByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return; // خیلی مهمه! بدون این خطا میده

        await _repository.DeleteAsync(entity);
    }

    public async Task UpdateNaturalAdditiveAsync(NaturalAdditiveDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);
        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.ProductId = dto.ProductId;
        
        await _repository.UpdateAsync(entity);
    }

    public async Task<NaturalAdditiveDto> GetNaturalAdditiveByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        var res = new NaturalAdditiveDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Price = entity.Price,
            ProductId = entity.ProductId,
        };
        
        return res;
    }

    public async Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveAsync()
    {
        var entities = await _repository.GetAllAsync();

        var res = entities.Select(x => new NaturalAdditiveDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            ProductId = x.ProductId
        }).ToList();
        
        return res;
    }

    public async Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveByProductIdAsync(NaturalAdditiveDto dto)
    {
        var entities = _repository
            .GetWithInclude(x=>x.Product)
            .Where(x=>x.ProductId == dto.ProductId);

        var res = entities.Select(x => new NaturalAdditiveDto
        {
           
            Name = x.Name,
            Price = x.Price,
        }).ToList();

        return res;
    }

    public async Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveByProductIdAsync(int id)
    {
        var entities = await _repository.GetAllAsync();
           
        
        var res = entities
            .Where(x=>x.ProductId == id)
            .Select(x => new NaturalAdditiveDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            ProductId = x.ProductId
        }).ToList();

        return res;
    }
}