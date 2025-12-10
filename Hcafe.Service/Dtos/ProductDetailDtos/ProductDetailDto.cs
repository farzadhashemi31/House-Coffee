using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Hcafe.Service.Dtos.ProductDetailDtos;

public class ProductDetailDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } 

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int ProductId { get; set; }

    public int? PercentageOfSale { get; set; }
    public decimal? PriceAfterSale { get; set; }
    
    public string? ImagePath { get; set; }
    public string? OldImagePath { get; set; }
    public string? ProductName { get; set; }
    public IFormFile? ImageFile { get; set; } 
}