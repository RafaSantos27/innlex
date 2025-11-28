using Dapper;
using InnLex.Api.Dtos;
using InnLex.Api.Dtos.Casos;
using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Data.Query;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Queries
{
    public interface ICasoQueries
	{
        PagedResultDto<CasoListDto> GetList(TableFilterModel queryArguments);

        PagedResultDto<CasoListDto> GetListPorPessoa(Guid id, TableFilterModel queryArguments);

        CasoDto Get(Guid id);

		List<AutocompleteBuscaDto> BuscarPasta(string termo);

		List<AutocompleteBuscaDto> BuscarVara(string termo);

		List<AutocompleteBuscaDto> BuscarForo(string termo);

		List<AutocompleteBuscaDto> BuscarAcao(string termo);

		List<AutocompleteBuscaDto> BuscarCaso(string termo);

		List<AutocompleteBuscaDto> BuscarQualificacao(string termo);
	}

    public class CasoQueries : BaseQueries, ICasoQueries
	{
        public CasoQueries(ApplicationDbContext context, INotificator notificator, IAspNetUser user) : base(context, notificator, user) { }

		private static string CasoListSql() => @"
			SELECT
				C.Id
			,	CASE WHEN P.Id IS NULL THEN 0 ELSE 1 END AS Processo
			,	C.Titulo
			,	CASE WHEN P.Id IS NULL THEN 'Caso' ELSE 'Processo' END AS Tipo
			,	CC.ClienteId
			,	CC.Cliente
			,	COALESCE(P3.Nome, '') AS Pasta
			,	CASE WHEN P.Id IS NULL THEN '' ELSE P.Numero END AS ProcessoNumero
			,	C.ResponsavelId
			,	C.Ativo
			,	C.CriadoEm
			,	C.CriadoPorId
			,	C.AlteradoEm
			,	C.AlteradoPorId
			FROM
				Caso C
			LEFT JOIN
				Processo P
			ON	P.CasoId = C.Id
			OUTER APPLY (
				SELECT
					TOP 1
					CC.PessoaId AS ClienteId
				,	P2.RazaoSocial AS Cliente
				FROM
					CasoCliente CC
				INNER JOIN
					Pessoa P2
				ON	P2.Id = CC.PessoaId
				WHERE
					CC.CasoId = C.Id
				AND CC.Principal = 1
			) CC
			LEFT JOIN
				Pasta P3
			ON	P3.Id = C.PastaId
		";

        public PagedResultDto<CasoListDto> GetList(TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<CasoListDto>();

			var sql = $@"
				SELECT
					C.Id
				,	C.Processo
				,	C.Titulo
				,	C.Tipo
				,	C.ClienteId
				,	C.Cliente
				,	C.Pasta
				,	C.ProcessoNumero
				,	C.Ativo
				,	C.CriadoEm
				,	C.CriadoPorId
				,	C.AlteradoEm
				,	C.AlteradoPorId
				FROM (
					{CasoListSql()}
				) C
				{query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(C.Id)
                FROM (
                    {CasoListSql()}
                ) C
                {query.BuildArguments(queryArguments, false)}
			";

            var parametros = new DynamicParameters();

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<CasoListDto>
            {
                List = queryResult.Read<CasoListDto>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public PagedResultDto<CasoListDto> GetListPorPessoa(Guid id, TableFilterModel queryArguments)
        {
            var query = new QueryBuilder<CasoListDto>();

			query.AdditionalWhereList(new()
			{
                @"
						C.ClienteId = @Id
					OR	CE.PessoaId = @Id
				"
            });

            var sql = $@"
				SELECT
					C.Id
				,	C.Processo
				,	C.Titulo
				,	C.Tipo
				,	C.ClienteId
				,	C.Cliente
				,	C.Pasta
				,	C.ProcessoNumero
				,	C.Ativo
				,	C.CriadoEm
				,	C.CriadoPorId
				,	C.AlteradoEm
				,	C.AlteradoPorId
				FROM (
					{CasoListSql()}
				) C
				LEFT JOIN
					CasoEnvolvido CE
				ON	CE.CasoId = C.Id
				LEFT JOIN
					CasoAcessoEnvolvido CAE
				ON	CAE.CasoId = C.Id
				{query.BuildArguments(queryArguments)}

                SELECT
                    COUNT(C.Id)
                FROM (
                    {CasoListSql()}
                ) C
				LEFT JOIN
					CasoEnvolvido CE
				ON	CE.CasoId = C.Id
				LEFT JOIN
					CasoAcessoEnvolvido CAE
				ON	CAE.CasoId = C.Id
                {query.BuildArguments(queryArguments, false)}
			";

            var parametros = new DynamicParameters();

			parametros.Add("@Id", id);

            query.Parameters.ForEach(x => parametros.Add(x.Key, x.Value));

            var queryResult = _context.Database.GetDbConnection().QueryMultiple(sql, parametros);

            return new PagedResultDto<CasoListDto>
            {
                List = queryResult.Read<CasoListDto>(),
                TotalResults = queryResult.Read<int>().FirstOrDefault()
            };
        }

        public CasoDto Get(Guid id)
		{
			var caso = _context.Caso.Where(x => x.Id == id)
                           .Include(x => x.Pasta)
                           .Include(x => x.CasoClientes).ThenInclude(x => x.Pessoa)
                           .Include(x => x.CasoClientes).ThenInclude(x => x.Qualificacao)
                           .Include(x => x.CasoEnvolvidos).ThenInclude(x => x.Pessoa)
                           .Include(x => x.CasoEnvolvidos).ThenInclude(x => x.Qualificacao)
                           .Include(x => x.Responsavel)
						   .Include(x => x.Processo!).ThenInclude(x => x.Vara)
                           .Include(x => x.Processo!).ThenInclude(x => x.Foro)
                           .Include(x => x.Processo!).ThenInclude(x => x.Acao)
                           .First();

            return CasoDto.FromModel(caso);
		}

		public List<AutocompleteBuscaDto> BuscarPasta(string termo)
		{
            var sql = $@"
				SELECT
					P.Id
				,	P.Nome
				FROM
					Pasta P
				WHERE
					P.Ativo = 1
				AND P.Nome COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					P.Nome
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
        }

		public List<AutocompleteBuscaDto> BuscarQualificacao(string termo)
		{
			var sql = $@"
				SELECT
					Q.Id
				,	Q.Nome
				FROM
					Qualificacao Q
				WHERE
					Q.Ativo = 1
				AND Q.Nome COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					Q.Nome
			";

			return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
		}

		public List<AutocompleteBuscaDto> BuscarVara(string termo)
		{
            var sql = $@"
				SELECT
					V.Id
				,	V.Nome
				FROM
					Vara V
				WHERE
					V.Ativo = 1
				AND V.Nome COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					V.Nome
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
		}

		public List<AutocompleteBuscaDto> BuscarForo(string termo)
		{
            var sql = $@"
				SELECT
					F.Id
				,	F.Nome
				FROM
					Foro F
				WHERE
					F.Ativo = 1
				AND F.Nome COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					F.Nome
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
        }

		public List<AutocompleteBuscaDto> BuscarAcao(string termo)
		{
            var sql = $@"
				SELECT
					A.Id
				,	A.Nome
				FROM
					Acao A
				WHERE
					A.Ativo = 1
				AND A.Nome COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					A.Nome
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
        }

		public List<AutocompleteBuscaDto> BuscarCaso(string termo)
		{
            var sql = $@"
				SELECT
					C.Id
				,	C.Titulo AS Nome
				FROM
					Caso C
				WHERE
					C.Ativo = 1
				AND C.Titulo COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
				ORDER BY
					C.Titulo
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
                           .ToList();
		}
	}
}
