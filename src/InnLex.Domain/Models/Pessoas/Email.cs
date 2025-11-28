using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Shared.Extensions;

namespace InnLex.Domain.Models.Pessoas
{
    public class Email : Entity, IAggregateRoot
    {
        protected Email() { }

        public Email(Pessoa pessoa, TipoEmail? tipoEmail, string? valor)
        {
            Pessoa = pessoa;
            TipoEmail = tipoEmail;
            Valor = valor;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
		public TipoEmail? TipoEmail { get; private set; }
        public string? Valor { get; private set; } = string.Empty;

        public override ValidationResult Validar() => new ValidatorEmailValido().Validate(this);
    }

    public class ValidatorEmailValido : AbstractValidator<Email>
    {
        public ValidatorEmailValido()
        {
            RuleFor(x => x.Valor)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .Must(x => x.IsEmail()).WithMessage("O campo {PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");
        }
    }
}
