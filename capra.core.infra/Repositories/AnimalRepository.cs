using capra.core.domain.Entities;
using capra.core.domain.Interfaces;
using capra.core.infra.Data;

namespace capra.core.infra.Repositories
{
    public class AnimalRepository : Repository<Animal>, IAnimalRepository
    {
        public AnimalRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
