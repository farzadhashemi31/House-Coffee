using HCafe.Data.Entities;
using Hcafe.Service.Dtos.ProductDtos;

namespace Hcafe.Service.Contraxts;

public interface IProductServices
{
    Task AddProductAsync(AddProductDto dto);
    Task UpdateProductAsync(UpdateProductDto dto);
    Task DeleteProductAsync(int id);
    Task<List<GetProductDto>> GetAllProductsAsync();
    Task<GetProductDto> GetProductByIdAsync(int id);
   
}