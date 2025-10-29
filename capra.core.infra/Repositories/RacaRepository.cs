using capra.core.domain.Entities;
using capra.core.domain.Interfaces;
using capra.core.infra.Data;

namespace capra.core.infra.Repositories
{
    public class RacaRepository : Repository<Raca>, IRacaRepository
    {
        public RacaRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
