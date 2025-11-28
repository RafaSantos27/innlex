using FluentValidation;
using InnLex.Shared.Extensions;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class PerfilViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }

    public class PerfilViewModelValidation : AbstractValidator<PerfilViewModel>
    {
        public PerfilViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(50).WithMessage("{PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Nome");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .Must(x => x.IsEmail()).WithMessage("{PropertyName} deve ser um e-mail válido")
                .WithName("E-mail");

            RuleFor(x => x.Ativo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Ativo");
        }
    }
}
