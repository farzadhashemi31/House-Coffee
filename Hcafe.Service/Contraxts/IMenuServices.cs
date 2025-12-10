using Hcafe.Service.Dtos.MenuDtos;

namespace Hcafe.Service.Contraxts;

public interface IMenuServices
{
    Task<List<MenuDto>> GetAllMenusNamesAsync();
}