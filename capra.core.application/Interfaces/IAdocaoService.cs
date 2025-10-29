using capra.core.application.DTOs;

namespace capra.core.application.Interfaces
{
    public interface IAdocaoService
    {
        Task<IEnumerable<AdocaoDTO>> GetAllAdoceosAsync();
        Task<AdocaoDTO> GetAdocaoByIdAsync(int id);
        Task<AdocaoDTO> CreateAdocaoAsync(AdocaoDTO adocaoDto);
        Task UpdateAdocaoAsync(AdocaoDTO adocaoDto);
        Task DeleteAdocaoAsync(int id);
    }
}
