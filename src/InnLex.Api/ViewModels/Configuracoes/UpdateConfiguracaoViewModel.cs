using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Configuracoes
{
    public class UpdateConfiguracaoViewModel
    {
        public string SmtpServidor { get; set; } = string.Empty;
        public int SmtpPorta { get; set; }
        public string SmtpUsuario { get; set; } = string.Empty;
        public string SmtpSenha { get; set; } = string.Empty;
        public bool SmtpSsl { get; set; }
        public string FromNome { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public IFormFile Logo { get; set; } = null!;
        public string LogoNomeArquivo { get; set; } = string.Empty;
        public string NomeEmpresa { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;
        public string Whatsapp { get; set; } = string.Empty;
    }

    public class UpdateConfiguracaoViewModelValidation : AbstractValidator<UpdateConfiguracaoViewModel>
    {
        public UpdateConfiguracaoViewModelValidation()
        {
            RuleFor(x => x.SmtpServidor)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("SMTP - Servidor");

            RuleFor(x => x.SmtpPorta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .GreaterThanOrEqualTo(1).WithMessage("{PropertyName} deve ser maior ou igual a {ComparisonValue}")
                .LessThanOrEqualTo(65535).WithMessage("{PropertyName} deve ser menor ou igual a {ComparisonValue}")
                .WithName("SMTP - Servidor");

            RuleFor(x => x.SmtpUsuario)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("SMTP - Usuário");

            RuleFor(x => x.SmtpSenha)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 50).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("SMTP - Senha");

            RuleFor(x => x.SmtpSsl)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("SMTP - SSL");

            RuleFor(x => x.FromNome)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("SMTP - Nome de Origem");

            RuleFor(x => x.FromEmail)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("SMTP - E-mail  de Origem");

            RuleFor(x => x.NomeEmpresa)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Nome da Empresa");

            RuleFor(x => x.RazaoSocial)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Razão Social");

            RuleFor(x => x.Cnpj)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsCnpj()).WithMessage("{PropertyName} deve ser um CNPJ válido")
                .WithName("CNPJ");

            RuleFor(x => x.Endereco)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Endereço");

            RuleFor(x => x.Telefone)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 20).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Telefone");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(x => x.Site)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 150).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Site");

            RuleFor(x => x.Whatsapp)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(1, 20).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Whatsapp");
        }
    }
}
