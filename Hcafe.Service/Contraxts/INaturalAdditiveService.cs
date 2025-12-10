using Hcafe.Service.Dtos.NaturalAdditiveDto;

namespace Hcafe.Service.Contraxts;

public interface INaturalAdditiveService
{
    Task AddNaturalAdditiveAsync(NaturalAdditiveDto dto);
    Task DeleteNaturalAdditiveAsync(NaturalAdditiveDto dto);
    Task DeleteNaturalAdditiveByIdAsync(int id);
    Task UpdateNaturalAdditiveAsync(NaturalAdditiveDto dto);
    Task<NaturalAdditiveDto> GetNaturalAdditiveByIdAsync(int id);
    Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveAsync();
    Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveByProductIdAsync(NaturalAdditiveDto dto);

    Task<List<NaturalAdditiveDto>> GetAllNaturalAdditiveByProductIdAsync(int id);
}