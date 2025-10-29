using AutoMapper;
using capra.core.application.DTOs;
using capra.core.application.Interfaces;
using capra.core.domain.Entities;
using capra.core.domain.Interfaces;

namespace capra.core.application.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _animalRepository;
        private readonly IMapper _mapper;

        public AnimalService(IAnimalRepository animalRepository, IMapper mapper)
        {
            _animalRepository = animalRepository;
            _mapper = mapper;
        }

        public async Task<AnimalDTO> CreateAnimalAsync(AnimalDTO animalDto)
        {
            var animal = _mapper.Map<Animal>(animalDto);
            await _animalRepository.AddAsync(animal);
            await _animalRepository.SaveChangesAsync();
            return _mapper.Map<AnimalDTO>(animal);
        }

        public async Task DeleteAnimalAsync(int id)
        {
            var animal = await _animalRepository.GetByIdAsync(id);
            if (animal != null)
            {
                _animalRepository.Remove(animal);
                await _animalRepository.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<AnimalDTO>> GetAllAnimalsAsync()
        {
            var animals = await _animalRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AnimalDTO>>(animals);
        }

        public async Task<AnimalDTO> GetAnimalByIdAsync(int id)
        {
            var animal = await _animalRepository.GetByIdAsync(id);
            return _mapper.Map<AnimalDTO>(animal);
        }

        public async Task UpdateAnimalAsync(AnimalDTO animalDto)
        {
            var animal = _mapper.Map<Animal>(animalDto);
            _animalRepository.Update(animal);
            await _animalRepository.SaveChangesAsync();
        }
    }
}
