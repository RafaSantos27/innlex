using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Agenda.Audiencia
{
    public class Audiencia : Entity, IAggregateRoot
    {
        protected Audiencia() { }

        public Audiencia(
            string titulo,
            DateTime date,
            DateTime horaInicio,
            DateTime horaFim,
            int alerta,
            TipoAlerta tipoAlerta,
            string forum,
            string sala,
            string enderecoLocal,
            TipoModalidade? modalidade,
            string observacao,
            Caso caso,
            Pessoa responsavel)
        {
            Titulo = titulo;
            Data = date;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Forum = forum;
            Sala = sala;
            EnderecoLocal = enderecoLocal;
            Modalidade = modalidade;
            Observacao = observacao;
            Caso = caso;
            Responsavel = responsavel;
            _audienciaEtiquetas = new();
        }

        public string Titulo { get; private set; } = string.Empty;
        public DateTime Data { get; private set; }
        public DateTime HoraInicio { get; private set; }
        public DateTime HoraFim { get; private set; }
        public int Alerta { get; private set; }
        public TipoAlerta TipoAlerta { get; private set; }
        public string? Forum { get; private set; } = null;
        public string? Sala { get; private set; } = null;
        public string? EnderecoLocal { get; private set; } = null;
        public TipoModalidade? Modalidade { get; private set; } = null;
        public string Observacao { get; private set; } = string.Empty;
        public virtual Caso Caso { get; private set; } = null!;
        public virtual Pessoa Responsavel { get; private set; } = null!;

        public List<Etiqueta> _audienciaEtiquetas = new();
        public IReadOnlyCollection<Etiqueta> AudienciaEtiqueta => _audienciaEtiquetas;

        public void AdicionarTarefaEtiqueta(Etiqueta etiqueta) => _audienciaEtiquetas.Add(etiqueta);

        public void Update(
            string titulo,
            DateTime date,
            DateTime horaInicio,
            DateTime horaFim,
            int alerta,
            TipoAlerta tipoAlerta,
            string forum,
            string sala,
            string enderecoLocal,
            TipoModalidade? modalidade,
            string observacao,
            Caso caso,
            Pessoa responsavel)
        {
            Titulo = titulo;
            Data = date;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Forum = forum;
            Sala = sala;
            EnderecoLocal = enderecoLocal;
            Modalidade = modalidade;
            Observacao = observacao;
            Caso = caso;
            Responsavel = responsavel;
        }

        public void Update(
            DateTime date,
            DateTime horaInicio,
            DateTime horaFim)
        {
            Data = date;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
        }

        public override ValidationResult Validar() => new ValidatorsAudienciaValido().Validate(this);
    }

    public class ValidatorsAudienciaValido : AbstractValidator<Audiencia>
    {
        public ValidatorsAudienciaValido()
        {
        }
    }
}
    