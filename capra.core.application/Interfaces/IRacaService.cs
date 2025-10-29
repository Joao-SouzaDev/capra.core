using capra.core.application.DTOs;

namespace capra.core.application.Interfaces
{
    public interface IRacaService
    {
        Task<IEnumerable<RacaDTO>> GetAllRacasAsync();
        Task<RacaDTO> GetRacaByIdAsync(int id);
        Task<RacaDTO> CreateRacaAsync(RacaDTO racaDto);
        Task UpdateRacaAsync(RacaDTO racaDto);
        Task DeleteRacaAsync(int id);
    }
}
