using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using capra.core.infra.Data;
using capra.core.domain.Interfaces;
using capra.core.infra.Repositories;
using capra.core.application.Interfaces;
using capra.core.application.Services;
using capra.core.application.Mappings;

namespace capra.core.infra.ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IAdocaoRepository, AdocaoRepository>();
            services.AddScoped<IAnimalRepository, AnimalRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRacaRepository, RacaRepository>();
            // Add other repositories here

            services.AddScoped<IAdocaoService, AdocaoService>();
            services.AddScoped<IAnimalService, AnimalService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IRacaService, RacaService>();
            // Add other services here

            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            return services;
        }
    }
}
