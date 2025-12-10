using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.AboutUsDto;

namespace Hcafe.Service.Services;

public class AboutUsServices (IRepository<AboutUs> _repository) : IAboutUsServices
{
    public async Task AddAboutUsAsync(AboutUsDto dto)
    {
        var entity = new AboutUs()
        {
            
            ImagePath = dto.ImagePath,

        };
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAboutUsAsync(AboutUsDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);
        entity.ImagePath = dto.ImagePath;
        
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAboutUsAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        
        await _repository.DeleteAsync(entity);

    }

    public async Task<List<AboutUsDto>> GetAllAboutUsAsync()
    {
        var entities = await _repository.GetAllAsync();

        var res = entities.Select(x => new AboutUsDto
        {
            Id = x.Id,
            ImagePath = x.ImagePath
        }).ToList();

        return res;

    }

    public async Task<AboutUsDto> GetAboutUsByIdAsync(int id)
    {
        var entity  = await _repository.GetByIdAsync(id);

        var res = new AboutUsDto()
        {
            ImagePath = entity.ImagePath
        };
        
        return res;
    }
}