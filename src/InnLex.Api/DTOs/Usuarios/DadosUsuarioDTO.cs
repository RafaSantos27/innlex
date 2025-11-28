using InnLex.Domain.Identity;

namespace InnLex.Api.Dtos.Usuarios
{
	public class DadosUsuarioDto
    {
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public static DadosUsuarioDto FromModel(ApplicationUser user, string token) => new DadosUsuarioDto
        {
            Nome = user.Name,
            Email = user.Email,
            Token = token
        };
    }
}
