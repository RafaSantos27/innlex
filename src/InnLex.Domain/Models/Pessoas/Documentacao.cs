using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Shared.Extensions;

namespace InnLex.Domain.Models.Pessoas
{
    public class Documentacao : Entity, IAggregateRoot
    {
        protected Documentacao() { }

        public Documentacao(
            Pessoa pessoa,
            string inscricaoFederal,
            string inscricaoEstadual,
            string inscricaoMunicipal,
            bool? optanteSimples,
            string rg,
            string ctps,
            string pis,
            string tituloEleitor,
            string cnh,
            string passaporte,
            string certidaoReservista)
        {
            Pessoa = pessoa;
            InscricaoFederal = inscricaoFederal;
            InscricaoEstadual = inscricaoEstadual;
            InscricaoMunicipal = inscricaoMunicipal;
            OptanteSimples = optanteSimples;
            Rg = rg;
            Ctps = ctps;
            Pis = pis;
            TituloEleitor = tituloEleitor;
            Cnh = cnh;
            Passaporte = passaporte;
            CertidaoReservista = certidaoReservista;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
		public string? InscricaoFederal { get; private set; } = string.Empty;
        public string? InscricaoEstadual { get; private set; } = string.Empty;
        public string? InscricaoMunicipal { get; private set; } = string.Empty;
        public bool? OptanteSimples { get; private set; }
        public string? Rg { get; private set; } = string.Empty;
        public string? Ctps { get; private set; } = string.Empty;
        public string? Pis { get; private set; } = string.Empty;
        public string? TituloEleitor { get; private set; } = string.Empty;
        public string? Cnh { get; private set; } = string.Empty;
        public string? Passaporte { get; private set; } = string.Empty;
        public string? CertidaoReservista { get; private set; } = string.Empty;

        public void UpdateDate(
            string inscricaoFederal,
            string inscricaoEstadual,
            string inscricaoMunicipal,
            bool? optanteSimples,
            string rg,
            string ctps,
            string pis,
            string tituloEleitor,
            string cnh,
            string passaporte,
            string certidaoReservista)
        {
            InscricaoFederal = inscricaoFederal;
            InscricaoEstadual = inscricaoEstadual;
            InscricaoMunicipal = inscricaoMunicipal;
            OptanteSimples = optanteSimples;
            Rg = rg;
            Ctps = ctps;
            Pis = pis;
            TituloEleitor = tituloEleitor;
            Cnh = cnh;
            Passaporte = passaporte;
            CertidaoReservista = certidaoReservista;
        }

        public override ValidationResult Validar() => new ValidatorDocumentacaoValido().Validate(this);
    }

    public class ValidatorDocumentacaoValido : AbstractValidator<Documentacao>
    {
        public ValidatorDocumentacaoValido()
        {
            When(x => x.Pessoa.TipoPessoa == TipoPessoa.Fisica && (x.InscricaoFederal ?? "") != "", () =>
            {
                RuleFor(x => x.InscricaoFederal)
                    .Must(x => x.IsCpf()).WithMessage("O campo {PropertyName} deve ter um CPF válido")
                    .WithName("CPF");
            });

            When(x => x.Pessoa.TipoPessoa == TipoPessoa.Juridica && (x.InscricaoFederal ?? "") != "", () =>
            {
                RuleFor(x => x.InscricaoFederal)
                    .Must(x => x.IsCpf()).WithMessage("O campo {PropertyName} deve ter um CNPJ válido")
                    .WithName("CNPJ");
            });

            RuleFor(x => x.InscricaoEstadual)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Inscrição Estadual");

            RuleFor(x => x.InscricaoMunicipal)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Inscrição Municipal");

            RuleFor(x => x.Rg)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("RG");

            RuleFor(x => x.Ctps)
                .MaximumLength(40).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("CTPS");

            RuleFor(x => x.Pis)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("PIS");

            RuleFor(x => x.TituloEleitor)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("PIS");

            RuleFor(x => x.Cnh)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("PIS");

            RuleFor(x => x.Passaporte)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Passaporte");

            RuleFor(x => x.CertidaoReservista)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Certidão de Reservista");
        }
    }
}
