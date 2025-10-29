using capra.core.domain.Entities;
using capra.core.domain.Interfaces;
using capra.core.infra.Data;

namespace capra.core.infra.Repositories
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
