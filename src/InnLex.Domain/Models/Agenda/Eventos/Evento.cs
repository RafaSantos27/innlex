using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Agenda.Eventos
{
    public class Evento : Entity, IAggregateRoot
    {
        protected Evento() { }

        public Evento(
            string titulo,
            DateTime dataInicio,
            DateTime? horaInicio,
            DateTime dataFim,
            DateTime? horaFim,
            bool diaTodo,
            TipoRecorrencia? recorrencia,
            DateTime? recorrenciaFim,
            Guid? recorrenciaReferencia,
            string? enderecoLocal,
            TipoModalidade? modalidade,
            int alerta,
            TipoAlerta tipoAlerta,
            string observacao,
            TipoVinculo? tipo,
            Caso? caso,
            Atendimento? atendimento,
            Pessoa responsavel)
        {
            Titulo = titulo;
            DataInicio = dataInicio;
            HoraInicio = horaInicio;
            DataFim = dataFim;
            HoraFim = horaFim;
            DiaTodo = diaTodo;
            Recorrencia = recorrencia;
            RecorrenciaFim = recorrenciaFim;
            RecorrenciaReferencia = recorrenciaReferencia;
            EnderecoLocal = enderecoLocal;
            Modalidade = modalidade;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Observacao = observacao;
            Tipo = tipo;
            Caso = caso;
            Atendimento = atendimento;
            Responsavel = responsavel;
            _eventoEtiquetas = new();
        }

        public string Titulo { get; private set; } = string.Empty;
        public DateTime DataInicio { get; private set; }
        public DateTime? HoraInicio { get; private set; } = null;
        public DateTime DataFim { get; private set; }
        public DateTime? HoraFim { get; private set; } = null;
        public bool DiaTodo { get; private set; }
        public TipoRecorrencia? Recorrencia { get; private set; } = null;
        public DateTime? RecorrenciaFim { get; private set; } = null;
        public Guid? RecorrenciaReferencia { get; private set; } = null;
        public string? EnderecoLocal { get; private set; } = null;
        public TipoModalidade? Modalidade { get; private set; } = null;
        public int Alerta { get; private set; }
        public TipoAlerta TipoAlerta { get; private set; }
        public string Observacao { get; private set; } = string.Empty;
        public TipoVinculo? Tipo { get; set; }
        public virtual Caso? Caso { get; private set; } = null!;
        public virtual Atendimento? Atendimento { get; private set; } = null!;
        public virtual Pessoa Responsavel { get; private set; } = null!;

        private readonly List<Etiqueta> _eventoEtiquetas = new();
        public IReadOnlyCollection<Etiqueta> EventoEtiqueta => _eventoEtiquetas;

        public void DefineRecorrenciaReferencia(Guid id) => RecorrenciaReferencia = id;

        public void AdicionarTarefaEtiqueta(Etiqueta etiqueta) => _eventoEtiquetas.Add(etiqueta);

        public void Update (
            string titulo,
            DateTime dataInicio,
            DateTime? horaInicio,
            DateTime dataFim,
            DateTime? horaFim,
            bool diaTodo,
            TipoRecorrencia? recorrencia,
            DateTime? recorrenciaFim,
            Guid? recorrenciaReferencia,
            string? enderecoLocal,
            TipoModalidade? modalidade,
            int alerta,
            TipoAlerta tipoAlerta,
            string observacao,
            TipoVinculo? tipo,
            Caso? caso,
            Atendimento? atendimento,
            Pessoa responsavel)
        {
            Titulo = titulo;
            DataInicio = dataInicio;
            HoraInicio = horaInicio;
            DataFim = dataFim;
            HoraFim = horaFim;
            DiaTodo = diaTodo;
            Recorrencia = recorrencia;
            RecorrenciaFim = recorrenciaFim;
            RecorrenciaReferencia = recorrenciaReferencia;
            EnderecoLocal = enderecoLocal;
            Modalidade = modalidade;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Observacao = observacao;
            Tipo = tipo;
            Caso = caso;
            Atendimento = atendimento;
            Responsavel = responsavel;
        }

        public void Update(
            DateTime dataInicio,
            DateTime? horaInicio,
            DateTime dataFim,
            DateTime? horaFim,
            bool diaTodo)
        {
            DataInicio = dataInicio;
            HoraInicio = horaInicio;
            DataFim = dataFim;
            HoraFim = horaFim;
            DiaTodo = diaTodo;
        }

        public override ValidationResult Validar() => new ValidatorsEventoValido().Validate(this);
    }

    public class ValidatorsEventoValido : AbstractValidator<Evento>
    {
        public ValidatorsEventoValido()
        {
        }
    }
}
