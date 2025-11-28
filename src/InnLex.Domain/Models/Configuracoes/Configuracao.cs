using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Shared.Helpers;

namespace InnLex.Domain.Models.Configuracoes
{
    public class Configuracao : Entity, IAggregateRoot
    {
        public Configuracao() { }

        public Configuracao(
            string smtpServidor,
            int smtpPorta,
            string smtpUsuario,
            string smtpSenha,
            bool smtpSsl,
            string fromNome,
            string fromEmail,
            string logo,
            string nomeEmpresa,
            string razaoSocial,
            string cnpj,
            string endereco,
            string telefone,
            string email,
            string site,
            string whatsapp)
        {
            SmtpServidor = smtpServidor;
            SmtpPorta = smtpPorta;
            SmtpUsuario = smtpUsuario;
            SmtpSenha = smtpSenha;
            SmtpSsl = smtpSsl;
            FromNome = fromNome;
            FromEmail = fromEmail;
            Logo = logo;
            NomeEmpresa = nomeEmpresa;
            RazaoSocial = razaoSocial;
            Cnpj = cnpj;
            Endereco = endereco;
            Telefone = telefone;
            Email = email;
            Site = site;
            Whatsapp = whatsapp;
        }

        public string SmtpServidor { get; private set; } = string.Empty;
        public int SmtpPorta { get; private set; }
        public string SmtpUsuario { get; private set; } = string.Empty;
        public string SmtpSenha { get; private set; } = string.Empty;
        public bool SmtpSsl { get; private set; }
        public string FromNome { get; private set; } = string.Empty;
        public string FromEmail { get; private set; } = string.Empty;
        public string Logo { get; private set; } = string.Empty;
        public string NomeEmpresa { get; private set; } = string.Empty;
        public string RazaoSocial { get; private set; } = string.Empty;
        public string Cnpj { get; private set; } = string.Empty;
        public string Endereco { get; private set; } = string.Empty;
        public string Telefone { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Site { get; private set; } = string.Empty;
        public string Whatsapp { get; private set; } = string.Empty;
        
        public ValidationResult AtualizarInformacoes(
            string smtpServidor,
            int smtpPorta,
            string smtpUsuario,
            string smtpSenha,
            bool smtpSsl,
            string fromNome,
            string fromEmail,
            string logo,
            string nomeEmpresa,
            string razaoSocial,
            string cnpj,
            string endereco,
            string telefone,
            string email,
            string site,
            string whatsapp)
        {
            SmtpServidor = smtpServidor;
            SmtpPorta = smtpPorta;
            SmtpUsuario = smtpUsuario;
            SmtpSenha = smtpSenha;
            SmtpSsl = smtpSsl;
            FromNome = fromNome;
            FromEmail = fromEmail;
            Logo = logo;
            NomeEmpresa = nomeEmpresa;
            RazaoSocial = razaoSocial;
            Cnpj = cnpj;
            Endereco = endereco;
            Telefone = telefone;
            Email = email;
            Site = site;
            Whatsapp = whatsapp;
            ValidationResult = new ValidatorConfiguracaoValido().Validate(this);

            CryptSmtpPassword();

            return ValidationResult;
        }

        public void CryptSmtpPassword() => SmtpSenha = SecurityHelper.Crypt(SmtpSenha);

        public void DecryptSmtpPassword() => SmtpSenha = SecurityHelper.Decrypt(SmtpSenha);


        public override ValidationResult Validar() => new ValidatorConfiguracaoValido().Validate(this);
    }

    public class ValidatorConfiguracaoValido : AbstractValidator<Configuracao>
    {
        public ValidatorConfiguracaoValido()
        {
            RuleFor(c => c.Id)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");

            RuleFor(c => c.SmtpServidor)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("SMTP - Servidor");

            RuleFor(c => c.SmtpPorta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .InclusiveBetween(0, 65535).WithMessage("{PropertyName} deve estar entre {From} e {To}")
                .WithName("SMTP - Porta");

            RuleFor(c => c.SmtpUsuario)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("SMTP - Usuário");

            RuleFor(c => c.SmtpSenha)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(50).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("SMTP - Senha");

            RuleFor(c => c.SmtpSsl)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("SMTP - SSL");

            RuleFor(c => c.FromNome)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("E-mail - Nome de Origem");

            RuleFor(c => c.FromEmail)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .EmailAddress().WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail - Endereço de Origem");

            RuleFor(c => c.NomeEmpresa)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Nome da Empresa");

            RuleFor(c => c.RazaoSocial)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Razão Social");

            RuleFor(c => c.Cnpj)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(ValidationsHelper.IsCnpj).WithMessage("O CNPJ informado é invalido")
                .WithName("CNPJ");

            RuleFor(c => c.Endereco)
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Endereço");

            RuleFor(c => c.Telefone)
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Telefone");

            RuleFor(c => c.Email)
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .EmailAddress().WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(c => c.Site)
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Site");

            RuleFor(c => c.Whatsapp)
                .MaximumLength(250).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Whatsapp");
        }
    }
}
