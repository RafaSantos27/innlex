using System.ComponentModel.DataAnnotations;

namespace InnLex.Domain.Identity.Permissions
{
	public static class Permissions
	{
		[Display(GroupName = "Geral", Name = "Geral", Description = "Geral")]
		public const string Geral = "Geral";

		[Display(GroupName = "Configurações", Name = "Editar", Description = "Pode editar configurações")]
		public const string ConfiguracoesEditar = "Configuracoes.Editar";

		[Display(GroupName = "Usuarios", Name = "Adicionar", Description = "Pode adicionar usuários")]
		public const string UsuariosAdicionar = "Usuarios.Adicionar";

		[Display(GroupName = "Usuarios", Name = "Editar", Description = "Pode editar usuários")]
		public const string UsuariosEditar = "Usuarios.Editar";

		[Display(GroupName = "Usuarios", Name = "Listar", Description = "Pode listar usuários")]
		public const string UsuariosListar = "Usuarios.Listar";
	}
}
