using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class Telefone : Entity, IAggregateRoot
    {
        protected Telefone() { }

        public Telefone(Pessoa pessoa, TipoTelefone? tipoTelefone, string? numero, string? operadora)
        {
            Pessoa = pessoa;
            TipoTelefone = tipoTelefone;
            Numero = numero;
            Operadora = operadora;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
		public TipoTelefone? TipoTelefone { get; private set; }
        public string? Numero { get; private set; } = string.Empty;
		public string? Operadora { get; private set; } = string.Empty;

        public override ValidationResult Validar() => new ValidatorsTelefoneValido().Validate(this);
    }

    public class ValidatorsTelefoneValido : AbstractValidator<Telefone>
    {
        public ValidatorsTelefoneValido()
        {
            RuleFor(x => x.Numero)
                .MaximumLength(11).WithMessage("O campo {PropertyName} deve ter {MaxLength} caracteres")
                .WithName("Número");

            RuleFor(x => x.Operadora)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter {MaxLength} caracteres")
                .WithName("Operadora");
        }
    }
}
