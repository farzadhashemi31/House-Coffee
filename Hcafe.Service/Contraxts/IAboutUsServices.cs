using HCafe.Data.Entities;
using Hcafe.Service.Dtos.AboutUsDto;

namespace Hcafe.Service.Contraxts;

public interface IAboutUsServices
{
    Task AddAboutUsAsync(AboutUsDto dto);
    Task UpdateAboutUsAsync(AboutUsDto dto);
    Task DeleteAboutUsAsync(int id);
    Task<List<AboutUsDto>> GetAllAboutUsAsync();
    Task<AboutUsDto> GetAboutUsByIdAsync(int id);
}