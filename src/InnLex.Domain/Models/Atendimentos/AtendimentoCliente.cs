using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Atendimentos
{
    public class AtendimentoCliente : Entity, IAggregateRoot
    {
        protected AtendimentoCliente() { }

        public AtendimentoCliente(Atendimento atendimento, Pessoa pessoa, bool principal)
        {
            Atendimento = atendimento;
            Pessoa = pessoa;
            Principal = principal;
        }

        public virtual Atendimento Atendimento { get; private set; } = null!;
        public virtual Pessoa Pessoa { get; private set; } = null!;
        public bool Principal { get; private set; }

        public void DefinePrincipal(bool principal) => Principal = principal;

        public override ValidationResult Validar() => new ValidatorsAtendimentoCliente().Validate(this);
    }

    public class ValidatorsAtendimentoCliente : AbstractValidator<AtendimentoCliente>
    {
        public ValidatorsAtendimentoCliente()
        {
        }
    }
}
