using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class Endereco : Entity, IAggregateRoot
    {
        protected Endereco() { }

        public Endereco(
            Pessoa pessoa,
            TipoEndereco? tipoEndereco,
            string? cep,
            string? logradouro,
            string? numero,
            string? complemento,
            string? bairro,
            string? cidade,
            string? uf)
        {
            Pessoa = pessoa;
            TipoEndereco = tipoEndereco;
            Cep = cep;
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            Cidade = cidade;
            Uf = uf;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
		public TipoEndereco? TipoEndereco { get; private set; }
        public string? Cep { get; private set; } = string.Empty;
        public string? Logradouro { get; private set; } = string.Empty; 
        public string? Numero { get; private set; } = string.Empty;
        public string? Complemento { get; private set; } = string.Empty;
        public string? Bairro { get; private set; } = string.Empty;
        public string? Cidade { get; private set; } = string.Empty;
        public string? Uf { get; private set; } = string.Empty;

        public override ValidationResult Validar() => new ValidatorEnderecoValido().Validate(this);
    }

    public class ValidatorEnderecoValido : AbstractValidator<Endereco>
    {
        public ValidatorEnderecoValido()
        {
            RuleFor(x => x.Cep)
                .Length(8).WithMessage("O campo {PropertyName} deve ter {ExactLength} caracteres")
                .WithName("CEP");

            RuleFor(x => x.Logradouro)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Logradouro");

            RuleFor(x => x.Numero)
                .MaximumLength(10).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Número");

            RuleFor(x => x.Complemento)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Complemento");

            RuleFor(x => x.Bairro)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Bairro");

            RuleFor(x => x.Cidade)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Cidade");

            RuleFor(x => x.Uf)
                .Length(2).WithMessage("O campo {PropertyName} deve ter {ExactLength} caracteres")
                .WithName("Estado");
        }
    }
}
