using FluentValidation;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Pessoas
{
    public class AddPessoaViewModel
    {
        public TipoPessoa TipoPessoa { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string NomeFantasia { get; set; } = string.Empty;
        public TipoPerfil Perfil { get; set; }
        public List<AddTelefoneViewModel> Telefones = new();
        public List<AddEmailViewModel> Emails = new();
        public List<AddSiteViewModel> Sites = new();
        public List<AddEnderecoViewModel> Enderecos = new();
        public AddComplementoViewModel Complemento { get; set; } = null!;
        public AddDocumentacaoViewModel Documentacao { get; set; } = null!;
        public List<AddCredencialViewModel> Credenciais = new();
        public List<AddNotaViewModel> Notas = new();
    }

    public class AddPessoaViewModelValidation : AbstractValidator<AddPessoaViewModel>
    {
        public AddPessoaViewModelValidation()
        {
            RuleFor(x => x.TipoPessoa)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Tipo de Pessoa");

            RuleFor(x => x.RazaoSocial)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(100).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName(x => x.TipoPessoa == TipoPessoa.Fisica ? "Nome" : "Razão Social");

            RuleFor(x => x.NomeFantasia)
                .MaximumLength(100).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Nome Fantasia");

            RuleForEach(x => x.Telefones).SetValidator(new AddTelefoneViewModelValidation());

            RuleForEach(x => x.Emails).SetValidator(new AddEmailViewModelValidation());

            RuleForEach(x => x.Sites).SetValidator(new AddSiteViewModelValidation());

            RuleForEach(x => x.Enderecos).SetValidator(new AddEnderecoViewModelValidation());

            RuleFor(x => x.Complemento).SetValidator(x => new AddComplementoViewModelValidation(x.TipoPessoa));

            RuleFor(x => x.Documentacao).SetValidator(x => new AddDocumentacaoViewModelValidation(x.TipoPessoa));

            RuleForEach(x => x.Credenciais).SetValidator(new AddCredencialViewModelValidation());
        }
    }

    public class AddTelefoneViewModel
    {
        public TipoTelefone? TipoTelefone { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Operadora { get; set; } = string.Empty;
    }

    public class AddTelefoneViewModelValidation : AbstractValidator<AddTelefoneViewModel>
    {
        public AddTelefoneViewModelValidation()
        {
            RuleFor(x => x.Numero)
                .MaximumLength(11).WithMessage("O campo {PropertyName} deve ter {MaxLength} caracteres")
                .WithName("Número");

            RuleFor(x => x.Operadora)
                .MaximumLength(20).WithMessage("O campo {PropertyName} deve ter {MaxLength} caracteres")
                .WithName("Operadora");
        }
    }

    public class AddEmailViewModel
    {
        public TipoEmail? TipoEmail { get; set; }
        public string Valor { get; set; } = string.Empty;
    }

    public class AddEmailViewModelValidation : AbstractValidator<AddEmailViewModel>
    {
        public AddEmailViewModelValidation()
        {
            RuleFor(x => x.Valor)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .Must(x => x.IsEmail()).WithMessage("O campo {PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");
        }
    }

    public class AddSiteViewModel
    {
        public string Valor { get; set; } = string.Empty;
    }

    public class AddSiteViewModelValidation : AbstractValidator<AddSiteViewModel>
    {
        public AddSiteViewModelValidation()
        {
            RuleFor(x => x.Valor)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Site");
        }
    }

    public class AddEnderecoViewModel
    {
        public TipoEndereco? TipoEndereco { get; set; }
        public string Cep { get; set; } = string.Empty;
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
    }

    public class AddEnderecoViewModelValidation : AbstractValidator<AddEnderecoViewModel>
    {
        public AddEnderecoViewModelValidation()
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

    public class AddComplementoViewModel
    {
        public DateTime? Nascimento { get; set; }
        public string Empresa { get; set; } = string.Empty;
        public string Profissao { get; set; } = string.Empty;
        public string AtividadeEconomica { get; set; } = string.Empty;
        public string EstadoCivil { get; set; } = string.Empty;
        public Tratamento? Tratamento { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string NomePai { get; set; } = string.Empty;
        public string NomeMae { get; set; } = string.Empty;
        public string Naturalidade { get; set; } = string.Empty;
        public string Nacionalidade { get; set; } = string.Empty;
        public string Comentarios { get; set; } = string.Empty;
        public virtual AddContaBancariaViewModel ContaBancaria { get; set; } = null!;

    }

    public class AddComplementoViewModelValidation : AbstractValidator<AddComplementoViewModel>
    {
        public AddComplementoViewModelValidation(TipoPessoa tipoPessoa)
        {
            When(x => tipoPessoa == TipoPessoa.Fisica, () => {
                RuleFor(x => x.Empresa)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Empresa");
            }).Otherwise(() =>
            {
                RuleFor(x => x.Empresa)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Contato");
            });

            When(x => tipoPessoa == TipoPessoa.Fisica, () => {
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

            RuleFor(x => x.ContaBancaria).SetValidator(new AddContaBancariaViewModelValidation());
        }
    }

    public class AddContaBancariaViewModel
    {
        public TipoContaBancaria? TipoContaBancaria { get; set; }
        public string Banco { get; set; } = string.Empty;
        public string Agencia { get; set; } = string.Empty;
        public string Conta { get; set; } = string.Empty;
        public string Pix { get; set; } = string.Empty;
    }

    public class AddContaBancariaViewModelValidation : AbstractValidator<AddContaBancariaViewModel>
    {
        public AddContaBancariaViewModelValidation()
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

    public class AddDocumentacaoViewModel
    {
        public string InscricaoFederal { get; set; } = string.Empty;
        public string InscricaoEstadual { get; set; } = string.Empty;
        public string InscricaoMunicipal { get; set; } = string.Empty;
        public bool? OptanteSimples { get; set; }
        public string Rg { get; set; } = string.Empty;
        public string Ctps { get; set; } = string.Empty;
        public string Pis { get; set; } = string.Empty;
        public string TituloEleitor { get; set; } = string.Empty;
        public string Cnh { get; set; } = string.Empty;
        public string Passaporte { get; set; } = string.Empty;
        public string CertidaoReservista { get; set; } = string.Empty;
    }

    public class AddDocumentacaoViewModelValidation : AbstractValidator<AddDocumentacaoViewModel>
    {
        public AddDocumentacaoViewModelValidation(TipoPessoa tipoPessoa)
        {
            When(x => tipoPessoa == TipoPessoa.Fisica && (x.InscricaoFederal ?? "") != "", () =>
            {
                RuleFor(x => x.InscricaoFederal)
                    .Must(x => x.IsCpf()).WithMessage("O campo {PropertyName} deve ter um CPF válido")
                    .WithName("CPF");
            });

            When(x => tipoPessoa == TipoPessoa.Juridica && (x.InscricaoFederal ?? "") != "", () =>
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

    public class AddCredencialViewModel
    {
        public string Descricao { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Comentarios { get; set; } = string.Empty;
    }

    public class AddCredencialViewModelValidation : AbstractValidator<AddCredencialViewModel>
    {
        public AddCredencialViewModelValidation()
        {
            RuleFor(x => x.Descricao)
                .MaximumLength(30).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Descrição");

            RuleFor(x => x.Usuario)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Usuário");

            RuleFor(x => x.Senha)
                .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Senha");

            RuleFor(x => x.Comentarios)
                .MaximumLength(250).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Comentários");
        }
    }

    public class AddNotaViewModel
    {
        public Guid? Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }

    public class AddNotaViewModelValidation : AbstractValidator<AddNotaViewModel>
    {
        public AddNotaViewModelValidation()
        {
            RuleFor(x => x.Titulo)
                .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Título");
        }
    }

    public class UpdatePessoaViewModel : AddPessoaViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdatePessoaViewModelValidation : AbstractValidator<UpdatePessoaViewModel>
    {
        public UpdatePessoaViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }
}
