using AuthApi.DTOs.UsuarioDTOs;

namespace AuthApi.Interfaces
{
    public interface IAuthService
    {
        Task<UsuarioRespuestaDto> RegistrarAsync(UsuarioRegistroDto dto);
        Task<string> LoginAsync(UsuarioLoginDto dto);
        Task<IEnumerable<UsuarioListaDto>> GetUsuariosAsync();
    }

}
