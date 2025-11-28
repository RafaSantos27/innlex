using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class Complemento : Entity, IAggregateRoot
    {
        protected Complemento() { }

        public Complemento(
            Pessoa pessoa,
            DateTime? nascimento,
            string? empresa,
            string? profissao,
            string? atividadeEconomica,
            string? estadoCivil,
            Tratamento? tratamento,
            string? codigo,
            string? nomePai,
            string? nomeMae,
            string? naturalidade,
            string? nacionalidade,
            string? comentarios)
        {
            Pessoa = pessoa;
            Nascimento = nascimento;
            Empresa = empresa;
            Profissao = profissao;
            AtividadeEconomica = atividadeEconomica;
            EstadoCivil = estadoCivil;
            Tratamento = tratamento;
            Codigo = codigo;
            NomePai = nomePai;
            NomeMae = nomeMae;
            Naturalidade = naturalidade;
            Nacionalidade = nacionalidade;
            Comentarios = comentarios;
        }

		public virtual Pessoa Pessoa { get; private set; } = null!;
		public DateTime? Nascimento { get; private set; }
        public string? Empresa { get; private set; } = string.Empty;
        public string? Profissao { get; private set; } = string.Empty;
        public string? AtividadeEconomica { get; private set; } = string.Empty;
        public string? EstadoCivil { get; private set; } = string.Empty;
        public Tratamento? Tratamento { get; private set; }
        public string? Codigo { get; private set; } = string.Empty;
        public string? NomePai { get; private set; } = string.Empty;
        public string? NomeMae { get; private set; } = string.Empty;
        public string? Naturalidade { get; private set; } = string.Empty;
        public string? Nacionalidade { get; private set; } = string.Empty;
        public string? Comentarios { get; private set; } = string.Empty;
        public virtual ContaBancaria ContaBancaria { get; private set; } = null!;
        
        public void SetContaBancaria(ContaBancaria contaBancaria) => ContaBancaria = contaBancaria;

        public void UpdateData(
            DateTime? nascimento,
            string? empresa,
            string? profissao,
            string? atividadeEconomica,
            string? estadoCivil,
            Tratamento? tratamento,
            string? codigo,
            string? nomePai,
            string? nomeMae,
            string? naturalidade,
            string? nacionalidade,
            string? comentarios)
        {
            Nascimento = nascimento;
            Empresa = empresa;
            Profissao = profissao;
            AtividadeEconomica = atividadeEconomica;
            EstadoCivil = estadoCivil;
            Tratamento = tratamento;
            Codigo = codigo;
            NomePai = nomePai;
            NomeMae = nomeMae;
            Naturalidade = naturalidade;
            Nacionalidade = nacionalidade;
            Comentarios = comentarios;
        }

        public override ValidationResult Validar() => new ValidatorComplementoValido().Validate(this);
    }

    public class ValidatorComplementoValido : AbstractValidator<Complemento>
    {
        public ValidatorComplementoValido()
        {
            When(x => x.Pessoa.TipoPessoa == TipoPessoa.Fisica, () => {
                RuleFor(x => x.Empresa)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Empresa");
            }).Otherwise(() =>
            {
                RuleFor(x => x.Empresa)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Contato");
            });

            When(x => x.Pessoa.TipoPessoa == TipoPessoa.Fisica, () => {
                RuleFor(x => x.Profissao)
                    .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Profissão");
            }).Otherwise(() =>
            {
                RuleFor(x => x.Profissao)
                    .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Cargo");
            });

            RuleFor(x => x.AtividadeEconomica)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Atividade Econômica");

            RuleFor(x => x.EstadoCivil)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Estado Civil");

            RuleFor(x => x.Codigo)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Código");

            RuleFor(x => x.NomeMae)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Nome da Mãe");

            RuleFor(x => x.NomePai)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Nome do Pai");

            RuleFor(x => x.Naturalidade)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Naturalidade");

            RuleFor(x => x.Nacionalidade)
                .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Nacionalidade");

            RuleFor(x => x.ContaBancaria).SetValidator(new ValidatorContaBancariaValido());
        }
    }
}
