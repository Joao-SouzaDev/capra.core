using capra.core.domain.Entities;
using capra.core.domain.Interfaces;
using capra.core.infra.Data;

namespace capra.core.infra.Repositories
{
    public class AdocaoRepository : Repository<Adocao>, IAdocaoRepository
    {
        public AdocaoRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
