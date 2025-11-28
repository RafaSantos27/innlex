using Dapper;
using InnLex.Api.Dtos;
using InnLex.Api.Dtos.Agendas;
using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Domain.Identity;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Queries
{
    public interface IAgendaQueries
	{
		List<AgendaDto> Agendas(DateTime from, DateTime to);

        TarefaDto GetTarefa(Guid id);

        PrazoDto GetPrazo(Guid id);

        EventoDto GetEvento(Guid id);

        AudienciaDto GetAudiencia(Guid id);

        List<AutocompleteBuscaDto> BuscarCasoAtendimento(string termo);
    }

    public class AgendaQueries : BaseQueries, IAgendaQueries
	{
        public AgendaQueries(ApplicationDbContext context, INotificator notificator, IAspNetUser user) : base(context, notificator, user) { }

		public List<AgendaDto> Agendas(DateTime from, DateTime to)
		{
            var pessoaId = _context.ApplicationUser.Include(x => x.Pessoa).Where(x => x.Id == _user.ObterUserId()).First().Pessoa.Id;

			var agendas = new List<AgendaDto>();

			var prazos =  _context.Prazo.Include(x => x.Caso)
                               .Include(x => x.Responsavel)
                               .Where(x => x.DataLimite.Date >= from && x.DataLimite.Date <= to && x.Ativo)
                               .Select(x => AgendaDto.FromModel(x, pessoaId));

			agendas.AddRange(prazos);

            var tarefas = _context.Tarefa.Include(x => x.Caso)
                                         .Include(x => x.Atendimento)
                                         .Include(x => x.Responsavel)
                                         .Where(x => x.Data.Date >= from && x.Data.Date <= to && x.Ativo)
                                         .Select(x => AgendaDto.FromModel(x, pessoaId));

			agendas.AddRange(tarefas);

            var eventos = _context.Evento.Include(x => x.Caso)
                                         .Include(x => x.Atendimento)
                                         .Include(x => x.Responsavel)
                                         .Where(x => x.DataInicio.Date >= from && x.DataFim.Date <= to && x.Ativo)
                                         .Select(x => AgendaDto.FromModel(x, pessoaId));

            agendas.AddRange(eventos);

            var audiencia = _context.Audiencia.Include(x => x.Caso)
                                         .Include(x => x.Responsavel)
                                         .Where(x => x.Data.Date >= from && x.Data.Date <= to && x.Ativo)
                                         .Select(x => AgendaDto.FromModel(x, pessoaId));

            agendas.AddRange(audiencia);

            return agendas;
		}

		public TarefaDto GetTarefa(Guid id)
		{
			var tarefa = _context.Tarefa.Include(x => x.Caso)
                               .Include(x => x.Atendimento)
                               .Include(x => x.Responsavel)
                               .Where(x => x.Id == id)
                               .First();

			return TarefaDto.FromModel(tarefa);
		}

        public PrazoDto GetPrazo(Guid id)
        {
            var tarefa = _context.Prazo.Include(x => x.Caso)
                               .Include(x => x.Responsavel)
                               .Where(x => x.Id == id)
                               .First();

            return PrazoDto.FromModel(tarefa);
        }

        public EventoDto GetEvento(Guid id)
        {
            var tarefa = _context.Evento.Include(x => x.Caso)
                               .Include(x => x.Responsavel)
                               .Where(x => x.Id == id)
                               .First();

            return EventoDto.FromModel(tarefa);
        }

        public AudienciaDto GetAudiencia(Guid id)
        {
            var tarefa = _context.Audiencia.Include(x => x.Caso)
                               .Include(x => x.Responsavel)
                               .Where(x => x.Id == id)
                               .First();

            return AudienciaDto.FromModel(tarefa);
        }

        public List<AutocompleteBuscaDto> BuscarCasoAtendimento(string termo)
        {
            var sql = $@"
				SELECT
					C.Id
				,	C.Titulo AS Nome
				,	CASE WHEN P.Id IS NULL THEN 'Caso' ELSE 'Processo' END AS Dados
				FROM
					Caso C
				LEFT JOIN
					Processo P
				ON	P.CasoId = C.Id
				WHERE
					C.Ativo = 1
				AND C.Titulo COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'

				UNION

				SELECT
					A.Id
				,	A.Assunto AS Nome
				,	'Atendimento' AS Dados
				FROM
					Atendimento A
				WHERE
					A.Ativo = 1
				AND A.Assunto COLLATE {CollateStrings.Collate} LIKE '%' + @termo + '%'
			";

            return _context.Database.GetDbConnection()
                           .Query<AutocompleteBuscaDto>(sql, new { termo })
						   .OrderBy(x => x.Nome)
                           .ToList();
        }
    }
}
