using InnLex.Api.Dtos.Usuarios;
using InnLex.Api.Dtos;
using Microsoft.AspNetCore.Identity;
using InnLex.Domain.Identity.Permissions;
using InnLex.Domain.Identity;
using InnLex.Api.Dtos.Pessoas;
using InnLex.Data;
using InnLex.Data.Query.Models;
using InnLex.Data.Query;
using Dapper;
using InnLex.Api.Dtos.Casos;
using Microsoft.EntityFrameworkCore;
using InnLex.Domain.Models.Pessoas;
using InnLex.Api.Notification;

namespace InnLex.Api.Queries
{
	public interface IContaQueries
    {
        PagedResultDto<UsuarioListDTO> GetList(TableFilterModel queryArguments);

        Task<UsuarioDTO?> Perfil();

        Task<UsuarioDTO?> PerfilPorId(string id);

        Task<UsuarioDTO?> Usuario(string id);

        Task<List<PermissionDisplay>> PermissoesUsuario(string id);

        List<AutocompleteDTO> Responsaveis();
    }

    public class ContaQueries : BaseQueries, IContaQueries
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ContaQueries(
            UserManager<ApplicationUser> userManager,
			ApplicationDbContext context,
            INotificator notificator,
			IAspNetUser user) : base (context, notificator, user)
        {
            _userManager = userManager;
        }

        public PagedResultDto<UsuarioListDTO> GetList(TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<UsuarioListDTO>();

            var sql = $@"
                SELECT
	                A.Id
                ,	A.Name
                ,	A.Email
                ,	A.CriadoEm
                ,	A.CriadoPorId
                ,	A.AlteradoEm
                ,	A.AlteradoPorId
                FROM
	                AspNetUsers A
                {query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(A.Id)
                FROM
	                AspNetUsers A
                {query.BuildArguments(queryArguments, false)}
            ";

            var parametros = new DynamicParameters();

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<UsuarioListDTO>
            {
                List = queryResult.Read<UsuarioListDTO>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public async Task<UsuarioDTO?> Perfil()
        {
            var usuario = await _userManager.FindByIdAsync(_user.ObterUserId().ToString());

            if (usuario == null)
                return null;

            return UsuarioDTO.FromModel(usuario, false, false);
        }

        public async Task<UsuarioDTO?> PerfilPorId(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return null;

            return UsuarioDTO.FromModel(usuario, false);
        }

        public async Task<UsuarioDTO?> Usuario(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return null;

            return UsuarioDTO.FromModel(usuario, true, false);
        }

        public async Task<List<PermissionDisplay>> PermissoesUsuario(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null)
                return new();

            var claims = _userManager.GetClaimsAsync(usuario).Result;

            List<PermissionDisplay> permissions = PermissionDisplay.GetPermissions();

            return permissions.Where(x => claims.Any(y => y.Type == CustomClaimTypes.Permission && y.Value == x.Value)).ToList();
        }

        public List<AutocompleteDTO> Responsaveis()
        {
            var sql = $@"
                SELECT
	                P.Id,
	                P.RazaoSocial AS Nome
                FROM
	                Pessoa P
                WHERE
	                P.Ativo = 1
                AND P.Perfil = {(int)TipoPerfil.Usuario}
                ORDER BY
	                P.RazaoSocial
            ";

            return _context.Database.GetDbConnection().Query<AutocompleteDTO>(sql).ToList();
        }
    }
}
