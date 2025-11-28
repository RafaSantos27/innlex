using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class ContaBancaria : Entity, IAggregateRoot
    {
        protected ContaBancaria() { }

        public ContaBancaria(
			Complemento complemento,
			TipoContaBancaria? tipoContaBancaria,
            string? banco,
            string? agencia,
            string? conta,
            string? pix)
        {
            Complemento = complemento;
            TipoContaBancaria = tipoContaBancaria;
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Pix = pix;
        }

        public virtual Complemento Complemento { get; private set; } = null!;
		public TipoContaBancaria? TipoContaBancaria { get; private set; }
        public string? Banco { get; private set; } = string.Empty;
        public string? Agencia { get; private set; } = string.Empty;
        public string? Conta { get; private set; } = string.Empty;
        public string? Pix { get; private set; } = string.Empty;

        public void UpdateData(
            TipoContaBancaria? tipoContaBancaria,
            string? banco,
            string? agencia,
            string? conta,
            string? pix)
        {
            TipoContaBancaria = tipoContaBancaria;
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Pix = pix;
        }

        public override ValidationResult Validar() => new ValidatorContaBancariaValido().Validate(this);
    }

    public class ValidatorContaBancariaValido : AbstractValidator<ContaBancaria>
    {
        public ValidatorContaBancariaValido()
        {
            RuleFor(x => x.Banco)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Banco");

            RuleFor(x => x.Agencia)
                .MaximumLength(10).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Agência");

            RuleFor(x => x.Conta)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Conta");

            RuleFor(x => x.Pix)
                .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Pix");
        }
    }
}
