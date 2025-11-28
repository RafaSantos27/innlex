using InnLex.Data.Query.Attributes;
using InnLex.Domain.Identity;

namespace InnLex.Api.Dtos.Usuarios
{
    [AttributeQueryAlias("A")]
    public class UsuarioListDTO : EntityDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Ativo { get; set; }

        public static UsuarioListDTO FromModel(ApplicationUser model) => new()
        {
            Id = model.Id,
            Name = model.Name,
            Email = model.Email,
            Ativo = model.Pessoa.Ativo
        };
    }
}
