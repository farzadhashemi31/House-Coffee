using System.Reflection.Metadata.Ecma335;
using Hcafe.Service.Dtos.ProductDtos;

namespace Hcafe.Service.Dtos.ProductDetailDtos;

public class ProductDetailInProductDto
{
    public GetProductDto Product { get; set; }
    public List<ProductDetailDto> ProductDetails { get; set; }
    public List<NaturalAdditiveDto.NaturalAdditiveDto>? NaturalAdditive { get; set; }
    public List<ArtificialAdditiveDto.ArtificialAdditiveDto>? ArtificialAdditive { get; set; }
    public List<CoffeeRoastDtos.CoffeeRoastDto>? CoffeeRoast { get; set; }

}