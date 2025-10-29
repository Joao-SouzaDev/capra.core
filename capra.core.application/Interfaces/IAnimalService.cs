using capra.core.application.DTOs;

namespace capra.core.application.Interfaces
{
    public interface IAnimalService
    {
        Task<IEnumerable<AnimalDTO>> GetAllAnimalsAsync();
        Task<AnimalDTO> GetAnimalByIdAsync(int id);
        Task<AnimalDTO> CreateAnimalAsync(AnimalDTO animalDto);
        Task UpdateAnimalAsync(AnimalDTO animalDto);
        Task DeleteAnimalAsync(int id);
    }
}
