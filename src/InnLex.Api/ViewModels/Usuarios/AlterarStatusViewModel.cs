using FluentValidation;

namespace InnLex.Api.ViewModels.Usuarios
{
    public class AlterarStatusViewModel
    {
        public Guid Id { get; set; }
        public bool Ativo { get; set; }
    }

    public class AlterarStatusViewModelValidation : AbstractValidator<AlterarStatusViewModel>
    {
        public AlterarStatusViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");

            RuleFor(x => x.Ativo)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Ativo");
        }
    }
}
