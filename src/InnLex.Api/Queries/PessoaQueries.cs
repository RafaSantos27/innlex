using Dapper;
using InnLex.Api.Dtos;
using InnLex.Api.Dtos.Pessoas;
using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Data.Query;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;


namespace InnLex.Api.Queries
{
    public interface IPessoaQueries
    {
        PagedResultDto<PessoaListDto> GetList(TableFilterModel queryArguments);

        PessoaDto? Get(Guid id);

        List<NotaDto> GetNotas(Guid pessoaId);

        List<AutocompleteBuscaDto> BuscarPessoa(string razaoSocial, TipoPerfil[]? perfis);
    }

    public class PessoaQueries : BaseQueries, IPessoaQueries
    {
        public PessoaQueries(ApplicationDbContext context, INotificator notificator, IAspNetUser user) : base(context, notificator, user) { }

        public PagedResultDto<PessoaListDto> GetList(TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<PessoaListDto>();

            var baseSql = @$"
	            SELECT
		            P.Id
                ,   P.TipoPessoa
	            ,	P.RazaoSocial
	            ,	T.TipoTelefone
	            ,	T.Telefone
	            ,	E.TipoEmail
	            ,	E.Email
	            ,	D.InscricaoFederal AS Cpf
	            ,	P.Ativo
	            ,	P.CriadoEm
	            ,	P.CriadoPorId
	            ,	P.AlteradoEm
	            ,	P.AlteradoPorId
	            FROM
		            Pessoa P WITH(NOLOCK)
	            OUTER APPLY (
		            SELECT
			            TOP 1
			            T.TipoTelefone
		            ,	T.Numero AS Telefone
		            FROM
			            Telefone T WITH(NOLOCK)
		            WHERE
			            T.PessoaId = P.Id
	            ) T
	            OUTER APPLY (
		            SELECT
			            TOP 1
			            E.TipoEmail
		            ,	E.Valor AS Email
		            FROM
			            Email E WITH(NOLOCK)
		            WHERE
			            E.PessoaId = P.Id
	            ) E
	            OUTER APPLY (
		            SELECT
			            TOP 1
			            D.InscricaoFederal
		            FROM
			            Documentacao D WITH(NOLOCK)
		            WHERE
			            D.PessoaId = P.Id
	            ) D
            ";

            var sql = @$"
                SELECT
	                P.Id
                ,	P.TipoPessoa
                ,   {query.CaseEnumBuild("TipoPessoa", "TipoPessoaDescricao", "P")}
                ,	P.RazaoSocial
                ,	P.TipoTelefone
                ,   {query.CaseEnumBuild("TipoTelefone", "TipoTelefoneDescricao", "P")}
                ,	P.Telefone
                ,	P.TipoEmail
                ,   {query.CaseEnumBuild("TipoEmail", "TipoEmailDescricao", "P")}
                ,	P.Email
                ,	P.Cpf
                ,	P.Ativo
                ,	P.CriadoEm
                ,	P.CriadoPorId
                ,	P.AlteradoEm
                ,	P.AlteradoPorId
                FROM (
                    {baseSql}
                ) P
                {query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(P.Id)
                FROM (
                    {baseSql}
                ) P
                {query.BuildArguments(queryArguments, false)}
            ";

            var parametros = new DynamicParameters();

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<PessoaListDto>
            {
                List = queryResult.Read<PessoaListDto>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public PessoaDto? Get(Guid id)
        {
            var pessoa = _context.Pessoa.Include(x => x.Complemento)
                                       .Include(x => x.Complemento)
                                       .ThenInclude(x => x.ContaBancaria)
                                       .Include(x => x.Documentacao)
                                       .Include(x => x.Telefones)
                                       .Include(x => x.Emails)
                                       .Include(x => x.Sites)
                                       .Include(x => x.Enderecos)
                                       .Include(x => x.Credenciais)
                                       .FirstOrDefault(x => x.Id == id);

            if (pessoa == null)
            {
                _notificator.AddNotification("Contato inexistente.");
                return null;
            }

            return PessoaDto.FromModel(pessoa);
        }

        public List<NotaDto> GetNotas(Guid pessoaId)
        {
            var notas = _context.Nota.Include(x => x.CriadoPor!)
                                     .ThenInclude(x => x.Pessoa)
                                     .Include(x => x.AlteradoPor!)
                                     .ThenInclude(x => x.Pessoa)
                                     .Where(x => x.Pessoa.Id == pessoaId)
                                     .ToList();

            return notas.Select(x => NotaDto.FromModel(x)).ToList();
        }

		public List<AutocompleteBuscaDto> BuscarPessoa(string razaoSocial, TipoPerfil[]? perfis)
		{
            var sql = @$"
                SELECT
	                P.Id
                ,	P.RazaoSocial AS Nome
                FROM
	                Pessoa P
                WHERE
                    P.Ativo = 1
	            {(perfis != null && perfis.Length > 0 ? "AND P.Perfil IN @perfis" : "")}
                AND P.RazaoSocial COLLATE {CollateStrings.Collate} LIKE '%' + @RazaoSocial + '%'
                ORDER BY
	                P.RazaoSocial
            ";

            return _context.Database.GetDbConnection().Query<AutocompleteBuscaDto>(sql, new { RazaoSocial = razaoSocial, Perfis = perfis }).ToList();
		}
	}
}
