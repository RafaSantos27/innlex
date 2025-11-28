using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class UsuarioLoginViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    public class UsuarioLoginViewModelValidation : AbstractValidator<UsuarioLoginViewModel>
    {
        public UsuarioLoginViewModelValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(6, 100).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Senha");
        }
    }
}
