using Dapper;
using InnLex.Api.Dtos;
using InnLex.Api.Dtos.Atendimentos;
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
    public interface IAtendimentoQueries
    {
        PagedResultDto<AtendimentoListDto> GetList(TableFilterModel queryArguments);

        PagedResultDto<AtendimentoListDto> GetListPorPessoa(Guid id, TableFilterModel queryArguments);

        AtendimentoDto Get(Guid id);

        List<AnotacaoDto> GetAnotacoes(Guid id);

        AnotacaoDto GetPrimeiraAnotacao(Guid id);

        List<AutocompleteBuscaDto> BuscarCliente(string nome);
	
        AnotacaoDto GetAnotacao(Guid id);
	}

    public class AtendimentoQueries : BaseQueries, IAtendimentoQueries
    {
        public AtendimentoQueries(ApplicationDbContext context, INotificator notificator, IAspNetUser user) : base(context, notificator, user) { }

        private static string AtendimentoListSql() => @"
            SELECT
	            A.Id
            ,	A.DataInicio
            ,	A.Assunto
            ,	A.ResponsavelId
            ,	P.RazaoSocial AS Responsavel
            ,	A.Status AS Situacao
            ,   A.Prioridade
            ,	AC.PessoaId AS ClienteId
            ,	AC.Pessoa AS Cliente
            ,	A.Ativo
            ,	A.CriadoEm
            ,	A.CriadoPorId
            ,	A.AlteradoEm
            ,	A.AlteradoPorId
            FROM
	            Atendimento A
            LEFT JOIN
	            Pessoa P
            ON	P.Id = A.ResponsavelId
            OUTER APPLY (
	            SELECT
		            TOP 1
		            AC.PessoaId
	            ,	P2.RazaoSocial AS Pessoa
	            FROM
		            AtendimentoCliente AC
	            INNER JOIN
		            Pessoa P2
	            ON	P2.Id = AC.PessoaId
	            WHERE
		            AC.AtendimentoId = A.Id
                AND AC.Principal = 1
            ) AC
        ";

        public PagedResultDto<AtendimentoListDto> GetList(TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<AtendimentoListDto>();

            var sql = @$"
                SELECT
                    A.Id
                ,	A.DataInicio
                ,	A.Assunto
                ,	A.ResponsavelId
                ,	A.Responsavel
                ,	A.Situacao
                ,   {query.CaseEnumBuild("Situacao", "SituacaoDescricao", "A")}
                ,	A.Prioridade
                ,   {query.CaseEnumBuild("Prioridade", "PrioridadeDescricao", "A")}
                ,	A.ClienteId
                ,	A.Cliente
                ,	A.Ativo
                ,	A.CriadoEm
                ,	A.CriadoPorId
                ,	A.AlteradoEm
                ,	A.AlteradoPorId
                FROM (
                    {AtendimentoListSql()}
                ) A
                {query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(A.Id)
                FROM (
                    {AtendimentoListSql()}
                ) A
                {query.BuildArguments(queryArguments, false)}
            ";

            var parametros = new DynamicParameters();

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<AtendimentoListDto>
            {
                List = queryResult.Read<AtendimentoListDto>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public PagedResultDto<AtendimentoListDto> GetListPorPessoa(Guid id, TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<AtendimentoListDto>();

            query.AdditionalWhereList(new() { @"A.ClienteId = @Id" });

            var sql = @$"
                SELECT
                    A.Id
                ,	A.DataInicio
                ,	A.Assunto
                ,	A.ResponsavelId
                ,	A.Responsavel
                ,	A.Situacao
                ,   {query.CaseEnumBuild("Situacao", "SituacaoDescricao", "A")}
                ,	A.Prioridade
                ,   {query.CaseEnumBuild("Prioridade", "PrioridadeDescricao", "A")}
                ,	A.ClienteId
                ,	A.Cliente
                ,	A.Ativo
                ,	A.CriadoEm
                ,	A.CriadoPorId
                ,	A.AlteradoEm
                ,	A.AlteradoPorId
                FROM (
                    {AtendimentoListSql()}
                ) A
                {query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(A.Id)
                FROM (
                    {AtendimentoListSql()}
                ) A
                {query.BuildArguments(queryArguments, false)}
            ";

            var parametros = new DynamicParameters();

            parametros.Add("@Id", id);

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<AtendimentoListDto>
            {
                List = queryResult.Read<AtendimentoListDto>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public AtendimentoDto Get(Guid id)
        {
            var atendimento = _context.Atendimento.Include(x => x.Responsavel)
                                                  .Include(x => x.Caso)
                                                  .Include(x => x.AtendimentoClientes)
                                                  .ThenInclude(x => x.Pessoa)
                                                  .Where(x => x.Id == id)
                                                  .First();

            return AtendimentoDto.FromModel(atendimento);
        }

        public List<AnotacaoDto> GetAnotacoes(Guid id)
        {
            var anotacoes = _context.Anotacao.Include(x => x.Responsavel).Where(x => x.Atendimento.Id == id).ToList();

            return anotacoes.Select(x => AnotacaoDto.FromModel(x)).ToList();
        }

        public AnotacaoDto GetPrimeiraAnotacao(Guid id)
        {
            var anotacao = _context.Anotacao.Include(x => x.Responsavel).OrderBy(x => x.Data).Where(x => x.Atendimento.Id == id).First();

            return AnotacaoDto.FromModel(anotacao);
        }

        public List<AutocompleteBuscaDto> BuscarCliente(string nome)
		{
            var sql = @$"
                SELECT
	                P.Id
                ,	P.RazaoSocial AS Nome
                FROM
	                Pessoa P
                WHERE
	                P.Perfil = {TipoPerfil.Usuario}
                AND P.RazaoSocial COLLATE {CollateStrings.Collate} LIKE '%' + @Nome + '%'
                ORDER BY
	                P.RazaoSocial
            ";

            return _context.Database.GetDbConnection()
                                    .Query<AutocompleteBuscaDto>(sql, new { Nome = nome })
                                    .ToList();
		}

		public AnotacaoDto GetAnotacao(Guid id)
		{
            var anotacao = _context.Anotacao.Include(x => x.Responsavel).Where(x => x.Id == id).First();

            return AnotacaoDto.FromModel(anotacao);
		}
	}
}
