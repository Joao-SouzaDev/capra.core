using AutoMapper;
using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using capra.core.domain.Entities;
using capra.core.domain.Interfaces;

namespace capra.core.application.Services
{
    public class AdocaoService : IAdocaoService
    {
        private readonly IAdocaoRepository _adocaoRepository;
        private readonly IMapper _mapper;

        public AdocaoService(IAdocaoRepository adocaoRepository, IMapper mapper)
        {
            _adocaoRepository = adocaoRepository;
            _mapper = mapper;
        }

        public async Task<AdocaoDTO> CreateAdocaoAsync(AdocaoDTO adocaoDto)
        {
            var adocao = _mapper.Map<Adocao>(adocaoDto);
            await _adocaoRepository.AddAsync(adocao);
            return _mapper.Map<AdocaoDTO>(adocao);
        }

        public async Task DeleteAdocaoAsync(int id)
        {
            var adocao = await _adocaoRepository.GetByIdAsync(id);
            if (adocao != null)
            {
                _adocaoRepository.Remove(adocao);
                await _adocaoRepository.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<AdocaoDTO>> GetAllAdoceosAsync()
        {
            var adocoes = await _adocaoRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AdocaoDTO>>(adocoes);
        }

        public async Task<AdocaoDTO> GetAdocaoByIdAsync(int id)
        {
            var adocao = await _adocaoRepository.GetByIdAsync(id);
            return _mapper.Map<AdocaoDTO>(adocao);
        }

        public async Task UpdateAdocaoAsync(AdocaoDTO adocaoDto)
        {
            var adocao = _mapper.Map<Adocao>(adocaoDto);
            _adocaoRepository.Update(adocao);
            await _adocaoRepository.SaveChangesAsync();
        }
    }
}
