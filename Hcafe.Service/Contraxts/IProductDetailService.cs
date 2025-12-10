using HCafe.Data.Entities;
using Hcafe.Service.Dtos.ProductDetailDtos;

namespace Hcafe.Service.Contraxts;

public interface IProductDetailService 
{
    Task AddProductDetail(ProductDetailDto productDetail);
    
    Task UpdateProductDetail(ProductDetailDto productDetail);
    Task DeleteProductDetail(int id);
    Task<ProductDetailDto> GetProductDetailByIdAsync(int id);
    Task<List<ProductDetailDto>> GetProductDetailsAsync();
    Task<List<ProductDetailDto>> GetAllProductDetailsAsync();
    Task<List<ProductDetailDto>> GetAllProductDetailsInProductAsync(int productId);
    
    Task AddSale(ProductDetailSaleDto dto);
    Task DeleteProductDetailSale(int id);
    Task<ProductDetailInProductDto> GetAllDetailsInProduct(int id);
    Task<List<ProductDetailDto>> GetAllProductDetailByProductId(int id);
}