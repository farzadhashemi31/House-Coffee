using Microsoft.AspNetCore.Http;

namespace Hcafe.Service.Dtos.AboutUsDto;

public class AboutUsDto
{
    public int Id { get; set; }
    public string? ImagePath { get; set; }
    public IFormFile ImageFile { get; set; }
}