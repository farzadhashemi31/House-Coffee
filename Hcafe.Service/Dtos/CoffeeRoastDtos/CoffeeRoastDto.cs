using Microsoft.AspNetCore.Http;

namespace Hcafe.Service.Dtos.CoffeeRoastDtos;

public class CoffeeRoastDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ImagePath { get; set; }
    public IFormFile ImageFile { get; set; }
    public string Description { get; set; }
}