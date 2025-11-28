using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Casos
{
    public class Qualificacao : Entity, IAggregateRoot
    {
        protected Qualificacao() { }

        public Qualificacao(string nome, TipoPolo tipoPolo)
        {
            Nome = nome;
            TipoPolo = tipoPolo;

            _casoClientes = new();
            _casoEnvolvidos = new();
        }

        public string Nome { get; private set; } = string.Empty;
        public  TipoPolo TipoPolo { get; private set; }

        private readonly List<CasoCliente> _casoClientes = new();
        public virtual IReadOnlyCollection<CasoCliente> CasoClientes => _casoClientes;

        private readonly List<CasoEnvolvido> _casoEnvolvidos = new();
        public virtual IReadOnlyCollection<CasoEnvolvido> CasoEnvolvidos => _casoEnvolvidos;

        public override ValidationResult Validar() => new ValidatorQualificacaoValido().Validate(this);
    }

    public class ValidatorQualificacaoValido : AbstractValidator<Qualificacao>
    {
        public ValidatorQualificacaoValido()
        {
        }
    }
}
