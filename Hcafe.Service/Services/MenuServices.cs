using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.MenuDtos;

namespace Hcafe.Service.Services;

public class MenuServices (IRepository<Menu> _repository) : IMenuServices
{
    public async Task<List<MenuDto>> GetAllMenusNamesAsync()
    {
        var entities = await _repository
            .GetAllAsync();

        var res = entities.Select(x => new MenuDto
        {
            Id = x.Id,
            Name = x.Name,
        }).ToList();
        
        return res;
    }
}