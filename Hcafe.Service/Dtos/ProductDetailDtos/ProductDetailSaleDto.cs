namespace Hcafe.Service.Dtos.ProductDetailDtos;

public class ProductDetailSaleDto
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public int ProductId { get; set; }
    public int PercentageSale { get; set; }
}