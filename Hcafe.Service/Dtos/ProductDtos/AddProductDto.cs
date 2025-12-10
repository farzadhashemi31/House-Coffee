using HCafe.Data.Entities;
using Microsoft.AspNetCore.Http;

namespace Hcafe.Service.Dtos.ProductDtos;

public class AddProductDto
{
    public int CategoryId{ get; set; }
    public string PersianName { get; set; }
    public string EnglishName { get; set; }
    public decimal Price { get; set; }
    public string ImagePath { get; set; }
    public IFormFile ImageFile { get; set; }
}