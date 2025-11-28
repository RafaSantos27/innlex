using InnLex.Api.Notification;
using InnLex.Api.ViewModels.Agenda;
using InnLex.Data;
using InnLex.Domain.Models.Agenda;
using InnLex.Domain.Models.Agenda.Audiencia;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Services
{
    public interface IAgendaService
    {
        Guid? AddTarefa(AddTarefaViewModel viewModel);

        Guid? UpdateTarefa(UpdateTarefaViewModel viewModel);

        Guid? UpdateTarefa(AlterarDatasViewModel viewModel);

        void DeleteTarefa(Guid id);

        Guid? AddPrazo(AddPrazoViewModel viewModel);

        Guid? UpdatePrazo(UpdatePrazoViewModel viewModel);

        Guid? UpdatePrazo(AlterarDatasViewModel viewModel);

        void DeletePrazo(Guid id);

        Guid? AddEvento(AddEventoViewModel viewModel);

        Guid? UpdateEvento(UpdateEventoViewModel viewModel);

        Guid? UpdateEvento(AlterarDatasViewModel viewModel);

        void DeleteEvento(Guid id);

        Guid? AddAudiencia(AddAudienciaViewModel viewModel);

        Guid? UpdateAudiencia(UpdateAudienciaViewModel viewModel);

        Guid? UpdateAudiencia(AlterarDatasViewModel viewModel);

        void DeleteAudiencia(Guid id);
    }

    public class AgendaService : BaseService, IAgendaService
    {
		public AgendaService(
            ApplicationDbContext context,
            INotificator notificator) : base(context, notificator)
        {
        }

		public Guid? AddTarefa(AddTarefaViewModel viewModel)
		{
            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

			Caso? caso = null;

			if (viewModel.Tipo == TipoVinculo.Caso)
				caso = _context.Caso.First(x => x.Id == viewModel.CasoAtendimento!.Id);

			Atendimento? atendimento = null;

			if (viewModel.Tipo == TipoVinculo.Atendimento)
				atendimento = _context.Atendimento.First(x => x.Id == viewModel.CasoAtendimento!.Id);

			var tarefa = new Tarefa(
                viewModel.Descricao,
				viewModel.Data.Date,
                viewModel.Tipo,
                viewModel.Prioridade,
                viewModel.Recorrencia,
                viewModel.RecorrenciaFim?.Date,
                caso,
                atendimento,
                responsavel);

            if (!ExecuteValidation(new ValidatorsTarefaValido(), tarefa)) return default;

			_context.Tarefa.Add(tarefa);

			if (viewModel.Recorrencia != null)
			{
                var dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, viewModel.Data);

                while (dataReferencia <= viewModel.RecorrenciaFim)
                {
                    var novaTarefa = Tarefa.Copiar(tarefa, dataReferencia);
                    _context.Tarefa.Add(novaTarefa);
                    dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, dataReferencia);
                }				
			}

			if (!(_context.SaveChanges() > 0))
				Notify(ContextStrings.RecordNotSaved);

			return tarefa.Id;
		}

        public Guid? UpdateTarefa(UpdateTarefaViewModel viewModel)
        {
            var tarefa = _context.Tarefa.Include(x => x.Caso)
                                        .Include(x => x.Atendimento)
                                        .Include(x => x.Responsavel)
                                        .Where(x => x.Id == viewModel.Id)
                                        .First();

            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            Caso? caso = tarefa.Caso;

            if (viewModel.Tipo == TipoVinculo.Caso)
                caso = _context.Caso.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            Atendimento? atendimento = tarefa.Atendimento;

            if (viewModel.Tipo == TipoVinculo.Atendimento)
                atendimento = _context.Atendimento.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            tarefa.Update(
                viewModel.Descricao,
                viewModel.Data.Date,
                viewModel.Tipo,
                viewModel.Prioridade,
                caso,
                atendimento,
                responsavel);

            if (!ExecuteValidation(new ValidatorsTarefaValido(), tarefa)) return default;

            _context.Tarefa.Update(tarefa);

            //if (viewModel.Recorrencia != null)
            //{
            //    var dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, viewModel.Data);

            //    while (dataReferencia <= viewModel.RecorrenciaFim)
            //    {
            //        var novaTarefa = Tarefa.Copiar(tarefa, dataReferencia);
            //        _context.Tarefa.Add(novaTarefa);
            //        dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, dataReferencia);
            //    }
            //}

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return tarefa.Id;
        }

        public Guid? UpdateTarefa(AlterarDatasViewModel viewModel)
        {
            var tarefa = _context.Tarefa.Include(x => x.Caso)
                                        .Include(x => x.Atendimento)
                                        .Include(x => x.Responsavel)
                                        .Where(x => x.Id == viewModel.Id)
                                        .First();

            tarefa.Update(viewModel.DataInicio.Date);

            if (!ExecuteValidation(new ValidatorsTarefaValido(), tarefa)) return default;

            _context.Tarefa.Update(tarefa);

            //if (viewModel.Recorrencia != null)
            //{
            //    var dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, viewModel.Data);

            //    while (dataReferencia <= viewModel.RecorrenciaFim)
            //    {
            //        var novaTarefa = Tarefa.Copiar(tarefa, dataReferencia);
            //        _context.Tarefa.Add(novaTarefa);
            //        dataReferencia = ProximaData((TipoRecorrencia)viewModel.Recorrencia, dataReferencia);
            //    }
            //}

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return tarefa.Id;
        }

        public void DeleteTarefa(Guid id)
        {
            var tarefa = _context.Tarefa.FirstOrDefault(x => x.Id == id);

            if (tarefa == null)
            {
                Notify("Tarefa inexiste");
                return;
            }

            tarefa.AlterarStatus();
            _context.Tarefa.Update(tarefa);

            if (tarefa.RecorrenciaReferencia != null)
            {
                var tarefaPrincipal = _context.Tarefa.First(x => x.Id == tarefa.RecorrenciaReferencia);

                tarefaPrincipal.AlterarStatus();
                _context.Update(tarefaPrincipal);

                var dependentesPrincipal = _context.Tarefa.Where(x => x.RecorrenciaReferencia == tarefaPrincipal.Id && x.Ativo).ToList();

                foreach (var dependente in dependentesPrincipal)
                {
                    dependente.AlterarStatus();
                    _context.Update(dependente);
                }
            }

            var referenciamAtual = _context.Tarefa.Where(x => x.RecorrenciaReferencia == tarefa.Id && x.Ativo).ToList();

            foreach(var referencia in referenciamAtual)
            {
                referencia.AlterarStatus();
                _context.Update(referencia);
            }

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordsNotUpdated);
        }

        public Guid? AddPrazo(AddPrazoViewModel viewModel)
        {
            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            var caso = _context.Caso.First(x => x.Id == viewModel.Caso.Id);

            var prazo = new Prazo(
                viewModel.Titulo,
                viewModel.DataLimite.Date,
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Observacao,
                caso,
                responsavel);

            if (!ExecuteValidation(new ValidatorsPrazoValido(), prazo)) return default;

            _context.Prazo.Add(prazo);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return prazo.Id;
        }

        public Guid? UpdatePrazo(UpdatePrazoViewModel viewModel)
        {
            var prazo = _context.Prazo.Include(x => x.Caso)
                                      .Include(x => x.Responsavel)
                                      .Where(x => x.Id == viewModel.Id)
                                      .First();

            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            var caso = _context.Caso.First(x => x.Id == viewModel.Caso.Id);

            prazo.Update(
                viewModel.Titulo,
                viewModel.DataLimite.Date,
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Observacao,
                caso,
                responsavel);

            if (!ExecuteValidation(new ValidatorsPrazoValido(), prazo)) return default;

            _context.Prazo.Update(prazo);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return prazo.Id;
        }

        public Guid? UpdatePrazo(AlterarDatasViewModel viewModel)
        {
            var prazo = _context.Prazo.Include(x => x.Caso)
                                      .Include(x => x.Responsavel)
                                      .Where(x => x.Id == viewModel.Id)
                                      .First();

            prazo.Update(viewModel.DataInicio.Date);

            if (!ExecuteValidation(new ValidatorsPrazoValido(), prazo)) return default;

            _context.Prazo.Update(prazo);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return prazo.Id;
        }

        public void DeletePrazo(Guid id)
        {
            var prazo = _context.Prazo.FirstOrDefault(x => x.Id == id);

            if (prazo == null)
            {
                Notify("Prazo inexistente");
                return;
            }

            prazo.AlterarStatus();
            _context.Prazo.Update(prazo);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotUpdated);
        }

        public Guid? AddEvento(AddEventoViewModel viewModel)
        {
            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            Caso? caso = null;

            if (viewModel.Tipo == TipoVinculo.Caso)
                caso = _context.Caso.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            Atendimento? atendimento = null;

            if (viewModel.Tipo == TipoVinculo.Atendimento)
                atendimento = _context.Atendimento.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            if (!viewModel.DiaTodo)
            {
                viewModel.HoraFim = new DateTime(
                    viewModel.DataFim.Year,
                    viewModel.DataFim.Month,
                    viewModel.DataFim.Day,
                    ((DateTime)viewModel.HoraFim!).Hour,
                    ((DateTime)viewModel.HoraFim!).Minute,
                    0);
            }

            var evento = new Evento(
                viewModel.Titulo,
                viewModel.DataInicio.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraInicio!).Hour, ((DateTime)viewModel.HoraInicio!).Minute, 0),
                viewModel.DataFim.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraFim!).Hour, ((DateTime)viewModel.HoraFim!).Minute, 0),
                viewModel.DiaTodo,
                viewModel.Recorrencia,
                viewModel.RecorrenciaFim?.Date,
                null,
                viewModel.EnderecoLocal,
                viewModel.Modalidade,
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Observacao,
                viewModel.Tipo,
                caso,
                atendimento,
                responsavel);

            if (!ExecuteValidation(new ValidatorsEventoValido(), evento)) return default;

            _context.Evento.Add(evento);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return evento.Id;
        }

        public Guid? UpdateEvento(UpdateEventoViewModel viewModel)
        {
            var evento = _context.Evento.Include(x => x.Caso)
                                        .Include(x => x.Atendimento)
                                        .Include(x => x.Responsavel)
                                        .Where(x => x.Id == viewModel.Id)
                                        .First();

            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            Caso? caso = evento.Caso;

            if (viewModel.Tipo == TipoVinculo.Caso)
                caso = _context.Caso.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            Atendimento? atendimento = evento.Atendimento;

            if (viewModel.Tipo == TipoVinculo.Atendimento)
                atendimento = _context.Atendimento.First(x => x.Id == viewModel.CasoAtendimento!.Id);

            if (!viewModel.DiaTodo)
            {
                viewModel.HoraFim = new DateTime(
                    viewModel.DataFim.Year,
                    viewModel.DataFim.Month,
                    viewModel.DataFim.Day,
                    ((DateTime)viewModel.HoraFim!).Hour,
                    ((DateTime)viewModel.HoraFim!).Minute,
                    0);
            }

            evento.Update(
                viewModel.Titulo,
                viewModel.DataInicio.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraInicio!).Hour, ((DateTime)viewModel.HoraInicio!).Minute, 0),
                viewModel.DataFim.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraFim!).Hour, ((DateTime)viewModel.HoraFim!).Minute, 0),
                viewModel.DiaTodo,
                viewModel.Recorrencia,
                viewModel.RecorrenciaFim?.Date,
                null,
                viewModel.EnderecoLocal,
                viewModel.Modalidade,
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Observacao,
                viewModel.Tipo,
                caso,
                atendimento,
                responsavel);

            if (!ExecuteValidation(new ValidatorsEventoValido(), evento)) return default;

            _context.Evento.Update(evento);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return evento.Id;
        }

        public Guid? UpdateEvento(AlterarDatasViewModel viewModel)
        {
            var evento = _context.Evento.Include(x => x.Caso)
                                        .Include(x => x.Atendimento)
                                        .Include(x => x.Responsavel)
                                        .Where(x => x.Id == viewModel.Id)
                                        .First();

            if (!viewModel.DiaTodo)
            {
                viewModel.HoraFim = new DateTime(
                    viewModel.DataFim.Year,
                    viewModel.DataFim.Month,
                    viewModel.DataFim.Day,
                    viewModel.HoraFim.Hour,
                    viewModel.HoraFim.Minute,
                    0);
            }

            evento.Update(
                viewModel.DataInicio.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, viewModel.HoraInicio.Hour, viewModel.HoraInicio.Minute, 0),
                viewModel.DataFim.Date,
                viewModel.DiaTodo ? null : new DateTime(1975, 1, 1, viewModel.HoraFim.Hour, viewModel.HoraFim!.Minute, 0),
                viewModel.DiaTodo);

            if (!ExecuteValidation(new ValidatorsEventoValido(), evento)) return default;

            _context.Evento.Update(evento);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return evento.Id;
        }

        public void DeleteEvento(Guid id)
        {
            var evento = _context.Evento.FirstOrDefault(x => x.Id == id);

            if (evento == null)
            {
                Notify("Evento inexistente");
                return;
            }

            evento.AlterarStatus();
            _context.Evento.Update(evento);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotUpdated);
        }

        public Guid? AddAudiencia(AddAudienciaViewModel viewModel)
        {
            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            var caso = _context.Caso.First(x => x.Id == viewModel.Caso!.Id);

            var audiencia = new Audiencia(
                viewModel.Titulo,
                viewModel.Data.Date,
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraInicio).Hour, ((DateTime)viewModel.HoraInicio).Minute, 0),
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraFim).Hour, ((DateTime)viewModel.HoraFim).Minute, 0),
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Forum ?? string.Empty,
                viewModel.Sala ?? string.Empty,
                viewModel.EnderecoLocal ?? string.Empty,
                viewModel.Modalidade,
                viewModel.Observacao,
                caso,
                responsavel);

            if (!ExecuteValidation(new ValidatorsAudienciaValido(), audiencia)) return default;

            _context.Audiencia.Add(audiencia);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return audiencia.Id;
        }

        public Guid? UpdateAudiencia(UpdateAudienciaViewModel viewModel)
        {
            var audiencia = _context.Audiencia.Include(x => x.Caso)
                                              .Include(x => x.Responsavel)
                                              .Where(x => x.Id == viewModel.Id)
                                              .First();

            var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

            var caso = _context.Caso.First(x => x.Id == viewModel.Caso!.Id);

            audiencia.Update(
                viewModel.Titulo,
                viewModel.Data.Date,
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraInicio).Hour, ((DateTime)viewModel.HoraInicio).Minute, 0),
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraFim).Hour, ((DateTime)viewModel.HoraFim).Minute, 0),
                viewModel.Alerta,
                viewModel.TipoAlerta,
                viewModel.Forum ?? string.Empty,
                viewModel.Sala ?? string.Empty,
                viewModel.EnderecoLocal ?? string.Empty,
                viewModel.Modalidade,
                viewModel.Observacao,
                caso,
                responsavel);

            if (!ExecuteValidation(new ValidatorsAudienciaValido(), audiencia)) return default;

            _context.Audiencia.Update(audiencia);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return audiencia.Id;
        }

        public Guid? UpdateAudiencia(AlterarDatasViewModel   viewModel)
        {
            var audiencia = _context.Audiencia.Include(x => x.Caso)
                                              .Include(x => x.Responsavel)
                                              .Where(x => x.Id == viewModel.Id)
                                              .First();

            audiencia.Update(
                viewModel.DataInicio.Date,
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraInicio).Hour, ((DateTime)viewModel.HoraInicio).Minute, 0),
                new DateTime(1975, 1, 1, ((DateTime)viewModel.HoraFim).Hour, ((DateTime)viewModel.HoraFim).Minute, 0));

            if (!ExecuteValidation(new ValidatorsAudienciaValido(), audiencia)) return default;

            _context.Audiencia.Update(audiencia);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return audiencia.Id;
        }

        public void DeleteAudiencia(Guid id)
        {
            var evento = _context.Audiencia.FirstOrDefault(x => x.Id == id);

            if (evento == null)
            {
                Notify("Audiência inexistente");
                return;
            }

            evento.AlterarStatus();
            _context.Audiencia.Update(evento);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotUpdated);
        }

        public static DateTime ProximaData(TipoRecorrencia recorrencia, DateTime dataAtual)
		{
			if (recorrencia == TipoRecorrencia.SegundaSexta)
			{
				dataAtual = dataAtual.AddDays(1);

				if (dataAtual.DayOfWeek == DayOfWeek.Saturday || dataAtual.DayOfWeek == DayOfWeek.Sunday)
					return ProximaData(recorrencia, dataAtual);

				return dataAtual;
			}

			return recorrencia switch
            {
                TipoRecorrencia.TodoDia => dataAtual.AddDays(1),
                TipoRecorrencia.TodaSemana => dataAtual.AddDays(7),
                TipoRecorrencia.TodoMes => dataAtual.AddMonths(1),
                TipoRecorrencia.TodoAno => dataAtual.AddYears(1),
                _ => throw new NotImplementedException(),
            };
        }
	}
}
