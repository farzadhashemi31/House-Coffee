using Hcafe.Service.Dtos.ProductDtos;

namespace Hcafe.Service.Dtos.CategoryDtos;

public class GetAllCategoryWithProductDto
{
    public string Name { get; set; }
    public List<GetProductDto> ProductDtos { get; set; }
}