using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Agenda;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Shared.Extensions;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Audiencia;

namespace InnLex.Api.Dtos.Agendas
{
    public class AgendaDto : EntityDto
    {
        public string TypeSchedule { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public bool AllDay { get; set; }
        public object Object { get; set; } = null!;

		public static AgendaDto FromModel(Prazo model, Guid pessoaId) => new AgendaDto
		{
			Id = model.Id,
			TypeSchedule = "prazo",
			Title = $"{(model.Responsavel.Id == pessoaId ? "Eu" : model.Responsavel.RazaoSocial.Split(" ").First())} - {model.Titulo}",
			Start = model.DataLimite,
			End = model.DataLimite,
			AllDay = true,
			Object = PrazoDto.FromModel(model)
		};

		public static AgendaDto FromModel(Tarefa model, Guid pessoaId) => new AgendaDto
		{
			Id = model.Id,
			TypeSchedule = "tarefa",
            Title = $"{(model.Responsavel.Id == pessoaId ? "Eu" : model.Responsavel.RazaoSocial.Split(" ").First())} - {model.Descricao}",
            Start = model.Data,
			End = model.Data,
			AllDay = true,
			Object = TarefaDto.FromModel(model)
		};

        public static AgendaDto FromModel(Evento model, Guid pessoaId) => new AgendaDto
        {
            Id = model.Id,
            TypeSchedule = "evento",
            Title = $"{(model.Responsavel.Id == pessoaId ? "Eu" : model.Responsavel.RazaoSocial.Split(" ").First())} - {model.Titulo}",
            Start = model.DataInicio.AddTime(model.HoraInicio),
            End = model.DataFim.AddTime(model.HoraFim),
            AllDay = model.DiaTodo,
            Object = EventoDto.FromModel(model)
        };

        public static AgendaDto FromModel(Audiencia model, Guid pessoaId) => new AgendaDto
        {
            Id = model.Id,
            TypeSchedule = "audiencia",
            Title = $"{(model.Responsavel.Id == pessoaId ? "Eu" : model.Responsavel.RazaoSocial.Split(" ").First())} - {model.Titulo}",
            Start = model.Data.AddTime(model.HoraInicio),
            End = model.Data.AddTime(model.HoraFim),
            AllDay = false,
            Object = AudienciaDto.FromModel(model)
        };
    }

	public class TarefaDto : EntityDto
	{
        public string Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public TipoVinculo? Tipo { get; set; }
        public string? TipoDescricao { get; set; } = string.Empty;
        public TipoPrioridade Prioridade { get; set; }
        public string PrioridadeDescricao { get; set; } = string.Empty;
        public TipoRecorrencia? Recorrencia { get; set; }
        public string? RecorrenciaDescricao { get; set; } = string.Empty;
        public DateTime? RecorrenciaFim { get; set; }
        public Guid? RecorrenciaReferencia { get; set; }
        public TarefaCasoDto? Caso { get; set; }
        public TarefaAtendimentoDto? Atendimento { get; set; }
        public Guid ResponsavelId { get; set; }
        public string Responsavel { get; set; } = string.Empty;

        public static TarefaDto FromModel(Tarefa model) => new()
        {
            Id = model.Id,
            Descricao = model.Descricao,
            Data = model.Data,
            Tipo = model.Tipo,
            TipoDescricao = model.Tipo?.GetName(),
            Prioridade = model.Prioridade,
            PrioridadeDescricao = model.Prioridade.GetName(),
            Recorrencia = model.Recorrencia,
            RecorrenciaDescricao = model.Recorrencia?.GetName(),
            RecorrenciaFim = model.RecorrenciaFim,
            RecorrenciaReferencia = model.RecorrenciaReferencia,
            Caso = model.Caso != null ? TarefaCasoDto.FromModel(model.Caso) : null,
            Atendimento = model.Atendimento != null ? TarefaAtendimentoDto.FromModel(model.Atendimento) : null,
            ResponsavelId = model.Responsavel.Id,
            Responsavel = model.Responsavel.RazaoSocial
        };
    }

    public class TarefaCasoDto : EntityDto
    {
        public bool Processo { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public static TarefaCasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Processo = model.Processo != null,
            Titulo = model.Titulo
        };
    }

    public class TarefaAtendimentoDto : EntityDto
    {
        public string Assunto { get; set; } = string.Empty;

        public static TarefaAtendimentoDto FromModel(Atendimento model) => new()
        {
            Id = model.Id,
            Assunto = model.Assunto
        };
    }

    public class PrazoDto : EntityDto
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataLimite { get; set; }
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string TipoAlertaDescricao { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public PrazoCasoDto Caso { get; set; } = null!;
        public Guid ResponsavelId { get; set; }

        public string Responsavel { get; set; } = string.Empty;

        public static PrazoDto FromModel(Prazo model) => new()
        {
            Id = model.Id,
            Titulo = model.Titulo,
            DataLimite = model.DataLimite,
            Alerta = model.Alerta,
            TipoAlerta = model.TipoAlerta,
            TipoAlertaDescricao = model.TipoAlerta.GetName(),
            Observacao = model.Observacao,
            Caso = PrazoCasoDto.FromModel(model.Caso),
            ResponsavelId = model.Responsavel.Id,
            Responsavel = model.Responsavel.RazaoSocial
        };
    }

    public class PrazoCasoDto : EntityDto
    {
        public bool Processo { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public static PrazoCasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Processo = model.Processo != null,
            Titulo = model.Titulo
        };
    }

    public class EventoDto : EntityDto
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime? HoraInicio { get; set; } = null;
        public DateTime DataFim { get; set; }
        public DateTime? HoraFim { get; set; } = null;
        public bool DiaTodo { get; set; }
        public TipoRecorrencia? Recorrencia { get; set; } = null;
        public string? RecorrenciaDescricao { get; set; } = null;
        public DateTime? RecorrenciaFim { get; set; } = null;
        public Guid? RecorrenciaReferencia { get; set; } = null;
        public string? EnderecoLocal { get; set; } = null;
        public TipoModalidade? Modalidade { get; set; } = null;
        public string? ModalidadeDescricao { get; set; } = null;
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string TipoAlertaDescricao { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public EventoCasoDto? Caso { get; set; } = null!;
        public EventoAtendimentoDto? Atendmento { get; set; } = null!;
        public Guid ResponsavelId { get; set; }
        public string Responsavel { get; set; } = string.Empty;

        public static EventoDto FromModel(Evento model) => new()
        {
            Id = model.Id,
            Titulo = model.Titulo,
            DataInicio = model.DataInicio,
            HoraInicio = model.HoraInicio,
            DataFim  = model.DataFim,
            HoraFim = model.HoraFim,
            DiaTodo = model.DiaTodo,
            Recorrencia = model.Recorrencia,
            RecorrenciaDescricao = model.Recorrencia?.GetName(),
            RecorrenciaFim = model.RecorrenciaFim,
            RecorrenciaReferencia = model.RecorrenciaReferencia,
            EnderecoLocal = model.EnderecoLocal,
            Modalidade = model.Modalidade,
            Alerta = model.Alerta,
            TipoAlerta = model.TipoAlerta,
            TipoAlertaDescricao = model.TipoAlerta.GetName(),
            Observacao = model.Observacao,
            Caso = model.Caso != null ? EventoCasoDto.FromModel(model.Caso) : null,
            Atendmento = model.Atendimento != null ? EventoAtendimentoDto.FromModel(model.Atendimento) : null,
            ResponsavelId = model.Responsavel.Id,
            Responsavel = model.Responsavel.RazaoSocial
        };
    }

    public class EventoCasoDto : EntityDto
    {
        public bool Processo { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public static EventoCasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Processo = model.Processo != null,
            Titulo = model.Titulo
        };
    }

    public class EventoAtendimentoDto : EntityDto
    {
        public string Assunto { get; set; } = string.Empty;

        public static EventoAtendimentoDto FromModel(Atendimento model) => new()
        {
            Id = model.Id,
            Assunto = model.Assunto
        };
    }

    public class AudienciaDto : EntityDto
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFim { get; set; }
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string TipoAlertaDescricao { get; set; } = string.Empty;
        public string? Forum { get; set; } = null;
        public string? Sala { get; set; } = null;
        public string? EnderecoLocal { get; set; } = null;
        public TipoModalidade? Modalidade { get; set; } = null;
        public string? ModalidadeDescricao { get; set; } = null;
        public string Observacao { get; set; } = string.Empty;
        public AudienciaCasoDto Caso { get; set; } = null!;
        public Guid ResponsavelId { get; set; }
        public string Responsavel { get; set; } = string.Empty;

        public static AudienciaDto FromModel(Audiencia model) => new()
        {
            Id = model.Id,
            Titulo = model.Titulo,
            Data = model.Data,
            HoraInicio = model.HoraInicio,
            HoraFim = model.HoraFim,
            Alerta = model.Alerta,
            TipoAlerta = model.TipoAlerta,
            TipoAlertaDescricao = model.TipoAlerta.GetName(),
            Forum = model.Forum,
            Sala = model.Sala,
            EnderecoLocal = model.EnderecoLocal,
            Modalidade = model.Modalidade,
            ModalidadeDescricao = model.Modalidade?.GetName(),
            Observacao = model.Observacao,
            Caso = AudienciaCasoDto.FromModel(model.Caso),
            ResponsavelId = model.Responsavel.Id,
            Responsavel = model.Responsavel.RazaoSocial
        };
    }

    public class AudienciaCasoDto : EntityDto
    {
        public bool Processo { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public static AudienciaCasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Processo = model.Processo != null,
            Titulo = model.Titulo
        };
    }
}

