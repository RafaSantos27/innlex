using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class RecuperarSenhaViewModel
    {
        public string Email { get; set; } = string.Empty;
    }

    public class RecuperarSenhaViewModelValidation : AbstractValidator<RecuperarSenhaViewModel>
    {
        public RecuperarSenhaViewModelValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");
        }
    }
}
