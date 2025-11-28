using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class UsuarioRegistroViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string SenhaConfirmacao { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }

    public class UsuarioRegistroViewModelValidation : AbstractValidator<UsuarioRegistroViewModel>
    {
        public UsuarioRegistroViewModelValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(6, 100).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Senha");

            RuleFor(x => x.SenhaConfirmacao)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Equal(x => x.Senha).WithMessage("{PropertyName} deve ver ser igual a {ComparisonProperty}")
                .WithName("Confirmação de Senha");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(50).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Nome");

            RuleFor(x => x.Ativo)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Ativo");
        }
    }
}
