using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ArtificialAdditiveDto;

namespace Hcafe.Service.Services;

public class ArtificialAdditiveServices (IRepository<ArtificialAdditive> _repository) : IArtificialAdditiveServices
{


    public async Task AddArtificialAdditiveAsync(ArtificialAdditiveDto dto)
    {
        var entity = new ArtificialAdditive
        {
            Name = dto.Name,
            Price = dto.Price,
            ProductId = dto.ProductId,
        };
        
        await _repository.AddAsync(entity);
    }

    public async Task DeleteArtificialAdditiveAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        
        await _repository.DeleteAsync(entity);
    }

    public async Task UpdateArtificialAdditiveAsync(ArtificialAdditiveDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);
        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.ProductId = dto.ProductId;
        
        await _repository.UpdateAsync(entity);
    }

    public async Task<ArtificialAdditiveDto> GetArtificialAdditiveByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        var res = new ArtificialAdditiveDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Price = entity.Price,
            ProductId = entity.ProductId,
        };
        
        return res;
    }

    public async Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveAsync()
    {
        var entities = await _repository.GetAllAsync();

        var res = entities.Select(x => new ArtificialAdditiveDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            ProductId = x.ProductId
        }).ToList();
        
        return res;
    }

    public async Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveByProductIdAsync(ArtificialAdditiveDto dto)
    {
        var entities = _repository
            .GetWithInclude(x=>x.Product)
            .Where(x=>x.ProductId == dto.ProductId);

        var res = entities.Select(x => new ArtificialAdditiveDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
        }).ToList();

        return res;
    }

    public async Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveByProductIdAsync(int id)
    {
        var entities = await _repository.GetAllAsync();
           
        
        var res = entities.Where(x=>x.ProductId == id).Select(x => new ArtificialAdditiveDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
        }).ToList();

        return res;
    }
}