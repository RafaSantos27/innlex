using InnLex.Domain.Identity;

namespace InnLex.Api.Dtos.Usuarios
{
	public class UsuarioDTO : EntityDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Ativo { get; set; }

        public static UsuarioDTO FromModel(ApplicationUser model, bool exibirSituacao = true, bool exibirDadosAdicionais = true)
        {
            UsuarioDTO dto =  new()
            {
                Id = model.Id,
                Name = model.Name,
                Email = model.Email
            };

            if (exibirSituacao)
                dto.Ativo = exibirSituacao;

            return dto;
        }
    }
}
