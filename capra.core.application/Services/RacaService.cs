using AutoMapper;
using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using capra.core.domain.Entities;
using capra.core.domain.Interfaces;

namespace capra.core.application.Services
{
    public class RacaService : IRacaService
    {
        private readonly IRacaRepository _racaRepository;
        private readonly IMapper _mapper;

        public RacaService(IRacaRepository racaRepository, IMapper mapper)
        {
            _racaRepository = racaRepository;
            _mapper = mapper;
        }

        public async Task<RacaDTO> CreateRacaAsync(RacaDTO racaDto)
        {
            var raca = _mapper.Map<Raca>(racaDto);
            await _racaRepository.AddAsync(raca);
            await _racaRepository.SaveChangesAsync();
            return _mapper.Map<RacaDTO>(raca);
        }

        public async Task DeleteRacaAsync(int id)
        {
            var raca = await _racaRepository.GetByIdAsync(id);
            if (raca != null)
            {
                _racaRepository.Remove(raca);
                await _racaRepository.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RacaDTO>> GetAllRacasAsync()
        {
            var racas = await _racaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RacaDTO>>(racas);
        }

        public async Task<RacaDTO> GetRacaByIdAsync(int id)
        {
            var raca = await _racaRepository.GetByIdAsync(id);
            return _mapper.Map<RacaDTO>(raca);
        }

        public async Task UpdateRacaAsync(RacaDTO racaDto)
        {
            var raca = _mapper.Map<Raca>(racaDto);
            _racaRepository.Update(raca);
            await _racaRepository.SaveChangesAsync();
        }
    }
}
