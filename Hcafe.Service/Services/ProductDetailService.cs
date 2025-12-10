using HCafe.Data.DbContxt;
using HCafe.Data.Entities;
using HCafe.Data.Repositiry;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.CategoryDtos;
using Hcafe.Service.Dtos.ProductDetailDtos;
using Hcafe.Service.Dtos.ProductDtos;
using Microsoft.EntityFrameworkCore;

namespace Hcafe.Service.Services;

public class ProductDetailService(
    IRepository<ProductDetail> _repository,
    ApplicationDbContext _context,
    INaturalAdditiveService _naturalAdditiveService,
    IArtificialAdditiveServices _artificialAdditiveService,
    ICoffeeRoastServices _coffeeRoastServices
) : IProductDetailService
{
    public async Task AddProductDetail(ProductDetailDto dto)
    {
        var entity = new ProductDetail
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            ImagePath = dto.ImagePath,
            ProductId = dto.ProductId
        };

        await _repository
            .AddAsync(entity);
    }

    public async Task UpdateProductDetail(ProductDetailDto productDetail)
    {
        var entity = await _repository
            .GetByIdAsync(productDetail.Id);

        entity.Name = productDetail.Name;
        entity.Price = productDetail.Price;
        entity.Description = productDetail.Description;
        entity.ImagePath = productDetail.ImagePath;
        entity.ProductId = productDetail.ProductId;

        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteProductDetail(int id)
    {
        var entity = await _repository
            .GetByIdAsync(id);

        await _repository.DeleteAsync(entity);
    }

    public async Task<ProductDetailDto> GetProductDetailByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        var res = new ProductDetailDto
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            Name = entity.Name,
            Price = entity.Price,
            Description = entity.Description,
            ImagePath = entity.ImagePath,
            PercentageOfSale = entity.PercentageOfSale,
            PriceAfterSale = entity.Price * entity.PriceAfterSale / 100

        };

        return res;
    }

    public async Task<List<ProductDetailDto>> GetProductDetailsAsync()
    {
        var entities = await _repository.GetAllAsync();

        var res = entities.Select(x => new ProductDetailDto
        {
            Name = x.Name,
            Price = x.Price,
            Description = x.Description,
            ImagePath = x.ImagePath,
            PercentageOfSale = x.PercentageOfSale,
            PriceAfterSale = x.Price * x.PriceAfterSale / 100

        }).ToList();

        return res;
    }

    public async Task<List<ProductDetailDto>> GetAllProductDetailsAsync()
    {
        var entity = await _repository.GetAllAsync();

        var res = entity.Select(x => new ProductDetailDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            Description = x.Description,
            ImagePath = x.ImagePath,
            PercentageOfSale = x.PercentageOfSale,
            PriceAfterSale = x.Price * x.PriceAfterSale / 100

        }).ToList();
        
        return res;
    }

    public async Task<List<ProductDetailDto>> GetAllProductDetailsInProductAsync(int productId)
    {
        var entity = _repository
            .GetWithInclude(x => x.Product);

        var product = entity
            .Where(x => x.ProductId == productId);

        var res = product.Select(x => new ProductDetailDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            Description = x.Description,
            ImagePath = x.ImagePath,
            PercentageOfSale = x.PercentageOfSale,
            PriceAfterSale = x.Price * x.PriceAfterSale / 100

        }).ToList();

        return res;

    }

   
    public async Task AddSale(ProductDetailSaleDto dto)
    {
        if (dto.ProductId <= 0) throw new ArgumentException("شناسه نامعتبر");

        var discount = dto.PercentageSale;
        var priceAfterSale = dto.Price - (dto.Price * discount / 100);
        
        var rows = await _context.ProductDetails
            .Where(p => p.Id == dto.ProductId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.PercentageOfSale, discount)
                .SetProperty(p => p.PriceAfterSale, priceAfterSale));

        if (rows == 0)
            throw new Exception("زیرمحصول یافت نشد یا قبلاً حذف شده است.");
    }
    
    public async Task DeleteProductDetailSale(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        entity.PercentageOfSale = null;

        await _repository.UpdateAsync(entity);

    }

    public async Task<ProductDetailInProductDto> GetAllDetailsInProduct(int id)
    {
        var productDetails = await GetAllProductDetailByProductId(id);
        
        var naturalAdditives = await _naturalAdditiveService
            .GetAllNaturalAdditiveByProductIdAsync(id);

        var artificialAdditive = await _artificialAdditiveService
            .GetAllArtificialAdditiveByProductIdAsync(id);

        var coffeeRoasts = await _coffeeRoastServices
            .GetAllCoffeeRoastByProductIdAsync(id);

        return new ProductDetailInProductDto()
        {
            ProductDetails = productDetails,
            ArtificialAdditive = artificialAdditive,
            CoffeeRoast = coffeeRoasts,
            NaturalAdditive = naturalAdditives,

        };
    }


    public async Task<List<ProductDetailDto>> GetAllProductDetailByProductId(int id)
    {
        var entities =  _repository.GetWithInclude(x=>x.Product);
       
        var res = entities
            .Where(x => x.ProductId == id)
            .Select(x => new ProductDetailDto
            {
                Name = x.Name,
                Price = x.Price,
                Description = x.Description,
                ImagePath = x.ImagePath,
                PercentageOfSale = x.PercentageOfSale,
                ProductName = x.Product.PersianName,

               
                PriceAfterSale = x.PercentageOfSale.HasValue
                    ? x.Price - (x.Price * x.PercentageOfSale.Value / 100)   
                    : x.Price  
            })
            .ToList();

        return res;
    }
}
    
    
