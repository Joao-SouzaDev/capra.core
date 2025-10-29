using capra.core.application.DTOs;

namespace capra.core.application.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> GetAllUsuariosAsync();
        Task<UsuarioDTO> GetUsuarioByIdAsync(int id);
        Task<UsuarioDTO> CreateUsuarioAsync(UsuarioDTO usuarioDto);
        Task UpdateUsuarioAsync(UsuarioDTO usuarioDto);
        Task DeleteUsuarioAsync(int id);
        Task<string> AuthenticateAsync(string username, string password);
    }
}
