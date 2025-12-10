using Hcafe.Service.Dtos.ArtificialAdditiveDto;

namespace Hcafe.Service.Contraxts;

public interface IArtificialAdditiveServices
{
    Task AddArtificialAdditiveAsync(ArtificialAdditiveDto dto);
    Task DeleteArtificialAdditiveAsync(int id);
    Task UpdateArtificialAdditiveAsync(ArtificialAdditiveDto dto);
    Task<ArtificialAdditiveDto> GetArtificialAdditiveByIdAsync(int id);
    Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveAsync();
    Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveByProductIdAsync(ArtificialAdditiveDto dto);
    Task<List<ArtificialAdditiveDto>> GetAllArtificialAdditiveByProductIdAsync(int id);
}