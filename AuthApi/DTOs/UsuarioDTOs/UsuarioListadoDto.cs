namespace AuthApi.DTOs.UsuarioDTOs
{
    public class UsuarioListaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty!;
        public string Email { get; set; } = string.Empty!;
    }
}
