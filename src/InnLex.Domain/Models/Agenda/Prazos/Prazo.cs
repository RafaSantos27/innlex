using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Agenda.Prazos
{
    public class Prazo : Entity, IAggregateRoot
    {
        protected Prazo() { }

        public Prazo(string titulo,
                     DateTime dataLimite,
                     int alerta,
                     TipoAlerta tipoAlerta,
                     string observacao,
                     Caso caso,
                     Pessoa responsavel)
        {
            Titulo = titulo;
            DataLimite = dataLimite;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Observacao = observacao;
            Caso = caso;
            Responsavel = responsavel;

            _prazoEtiqueta = new();
        }

        public string Titulo { get; private set; } = string.Empty;
        public DateTime DataLimite { get; private set; }
        public int Alerta { get; private set; }
        public TipoAlerta TipoAlerta { get; private set; }
        public string Observacao { get; private set; } = string.Empty;
        public virtual Caso Caso { get; private set; } = null!;
        public virtual Pessoa Responsavel { get; private set; } = null!;

        public List<Etiqueta> _prazoEtiqueta = new();
        public IReadOnlyCollection<Etiqueta> PrazoEtiqueta => _prazoEtiqueta;

        public void AdicionarPrazoEtiqueta(Etiqueta etiqueta) => _prazoEtiqueta.Add(etiqueta);

        public void Update(string titulo,
                     DateTime dataLimite,
                     int alerta,
                     TipoAlerta tipoAlerta,
                     string observacao,
                     Caso caso,
                     Pessoa responsavel)
        {
            Titulo = titulo;
            DataLimite = dataLimite;
            Alerta = alerta;
            TipoAlerta = tipoAlerta;
            Observacao = observacao;
            Caso = caso;
            Responsavel = responsavel;
        }

        public void Update(DateTime dataLimite) => DataLimite = dataLimite;

        public override ValidationResult Validar() => new ValidatorsPrazoValido().Validate(this);
    }

    public class ValidatorsPrazoValido : AbstractValidator<Prazo>
    {
        public ValidatorsPrazoValido()
        {
        }
    }
}
