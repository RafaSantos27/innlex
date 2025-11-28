using FluentValidation;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class AlterarSenhaViewModel
    {
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class AlterarSenhaViewModelValidation : AbstractValidator<AlterarSenhaViewModel>
    {
        public AlterarSenhaViewModelValidation()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Senha Atual");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Length(6, 15).WithMessage("{PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres")
                .WithName("Nova Senha");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Equal(x => x.NewPassword).WithMessage("{PropertyName} deve ver ser igual a {ComparisonProperty}")
                .WithName("Confirmar Nova Senha");
        }
    }
}
