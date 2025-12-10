using Hcafe.Service.Dtos.CoffeeRoastDtos;

namespace Hcafe.Service.Contraxts;

public interface ICoffeeRoastServices
{
    Task AddCoffeeRoastAsync(CoffeeRoastDto dto);
    Task DeleteCoffeeRoastAsync(CoffeeRoastDto dto);
    Task UpdateCoffeeRoastAsync(CoffeeRoastDto dto);
    Task<List<CoffeeRoastDto>> GetAllCoffeeRoastsAsync();
    Task<CoffeeRoastDto> GetCoffeeRoastByIdAsync(int id);
    Task<List<CoffeeRoastDto>> GetCoffeeRoastsByProductDetailIdAsync(int id);
    Task<List<CoffeeRoastDto>> GetAllCoffeeRoastByProductIdAsync(int id);
}