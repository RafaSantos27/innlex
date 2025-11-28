using FluentValidation;
using InnLex.Domain.Models.Casos;

namespace InnLex.Api.ViewModels.Casos
{
    public class AddCasoViewModel
    {
        public bool Processo { get; set; }
        public AutocompleteViewModel? Pasta { get; set; }
        public List<AddCasoClienteViewModel> Clientes = new();
        public List<AddCasoEnvolvidoViewModel> Envolvidos = new();
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public Guid Responsavel { get; set; }
        public TipoAcesso TipoAcesso { get; set; }
        public TipoInstancia? TipoInstancia { get; set; }
        public string Numero { get; set; } = string.Empty;
        public long? Juizo { get; set; }
        public AutocompleteViewModel? Vara { get; set; }
        public AutocompleteViewModel? Foro { get; set; }
        public AutocompleteViewModel? Acao { get; set; }
        public string Link { get; set; } = string.Empty;
        public decimal? ValorCausa { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public decimal? ValorCondenacao { get; set; }
    }

    public class AddCasoViewModelValidation : AbstractValidator<AddCasoViewModel>
    {
        public AddCasoViewModelValidation()
        {
            When(x => x.Pasta != null, () =>
            {
                RuleFor(x => x.Pasta!.Nome)
                    .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                    .WithName("Pasta");
            });

            RuleFor(x => x.Clientes)
                .Must(x => x.Where(y => (y.Pessoa.Id ?? Guid.Empty) == Guid.Empty && (y.Pessoa.Nome ?? "") == "").Count() == x.Count).WithMessage("{PropertyName} é obrigatório")
                .WithName("Clientes");

            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Título");

            RuleFor(x => x.Responsavel)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Responsável");

            RuleFor(x => x.TipoAcesso)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Tipo de Acesso");
        }
    }

    public class AddCasoClienteViewModel
    {
        public AutocompleteViewModel Pessoa { get; set; }
        public AutocompleteViewModel? Qualificacao { get; set; }
    }

    public class AddCasoEnvolvidoViewModel
    {
        public AutocompleteViewModel? Pessoa { get; set; }
        public AutocompleteViewModel? Qualificacao { get; set; }
    }

    public class UpdateCasoViewModel : AddCasoViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdateCasoViewModelValidation : AbstractValidator<UpdateCasoViewModel>
    {
        public UpdateCasoViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }
}
