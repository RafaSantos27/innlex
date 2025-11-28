using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class RedefinirSenhaViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class RedefinirSenhaViewModelValidation : AbstractValidator<RedefinirSenhaViewModel>
    {
        public RedefinirSenhaViewModelValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(6, 100).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Senha");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Equal(x => x.Password).WithMessage("{PropertyName} deve ver ser igual a {ComparisonProperty}")
                .WithName("Confirmação de Senha");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Token");
        }
    }
}
