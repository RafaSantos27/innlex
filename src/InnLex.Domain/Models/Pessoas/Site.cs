using InnLex.Domain.Contracts;
using FluentValidation.Results;
using FluentValidation;

namespace InnLex.Domain.Models.Pessoas
{
    public class Site : Entity, IAggregateRoot
    {
        protected Site() { }

        public Site(Pessoa pessoa, string? valor)
        {
            Pessoa = pessoa;
            Valor = valor;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
        public string? Valor { get; private set; } = string.Empty;

        public override ValidationResult Validar() => new ValidatorSiteValido().Validate(this);
    }

    public class ValidatorSiteValido : AbstractValidator<Site>
    {
        public ValidatorSiteValido()
        {
            RuleFor(x => x.Valor)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Site");
        }
    }
}
