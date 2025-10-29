using AutoMapper;
using capra.core.application.DTOs;
using capra.core.domain.Entities;

namespace capra.core.application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Adocao, AdocaoDTO>().ReverseMap();
            CreateMap<Animal, AnimalDTO>().ReverseMap();
            CreateMap<Usuario, UsuarioDTO>().ReverseMap();
            CreateMap<Raca, RacaDTO>().ReverseMap();
        }
    }
}
