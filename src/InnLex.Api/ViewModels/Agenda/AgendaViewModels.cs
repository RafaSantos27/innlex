using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Agenda;
using FluentValidation;

namespace InnLex.Api.ViewModels.Agenda
{
    public class AddTarefaViewModel
    {
        public string Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public TipoVinculo? Tipo { get; set; }
        public TipoPrioridade Prioridade { get; set; }
        public TipoRecorrencia? Recorrencia { get; set; }
        public DateTime? RecorrenciaFim { get; set; }
        public AutocompleteViewModel? CasoAtendimento { get; set; }
        public Guid Responsavel { get; set; }
    }

    public class AddTarefaViewModelValidation : AbstractValidator<AddTarefaViewModel>
    {
        public AddTarefaViewModelValidation()
        {
            RuleFor(x => x.Descricao)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(500).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Descrição");

            RuleFor(x => x.Data)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data");

            RuleFor(x => x.Prioridade)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Prioridade");

            When(x => x.Recorrencia != null, () =>
            {
                RuleFor(x => x.RecorrenciaFim)
                    .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                    .WithName("Fim da Recorrência");
            });

            RuleFor(x => x.Responsavel)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Responsável");
        }
    }

    public class UpdateTarefaViewModel : AddTarefaViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdateTarefaViewModelValidation : AbstractValidator<UpdateTarefaViewModel>
    {
        public UpdateTarefaViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }

    public class AddPrazoViewModel
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataLimite { get; set; }
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public AutocompleteViewModel Caso { get; set; } = null!;
        public Guid Responsavel { get; set; }
    }

    public class AddPrazoViewModelValidation : AbstractValidator<AddPrazoViewModel>
    {
        public AddPrazoViewModelValidation()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(500).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Título");

            RuleFor(x => x.DataLimite)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data Limite");

            RuleFor(x => x.Alerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Alerta");

            RuleFor(x => x.TipoAlerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Tipo de Alerta");

            RuleFor(x => x.Observacao)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(2000).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Observação");

            RuleFor(x => x.Caso)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Caso");

            RuleFor(x => x.Responsavel)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Responsável");
        }
    }

    public class UpdatePrazoViewModel : AddPrazoViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdatePrazoViewModelValidation : AbstractValidator<UpdatePrazoViewModel>
    {
        public UpdatePrazoViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }

    public class AddEventoViewModel
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime? HoraInicio { get; set; }
        public DateTime DataFim { get; set; }
        public DateTime? HoraFim { get; set; }
        public bool DiaTodo { get; set; }
        public TipoRecorrencia? Recorrencia { get; set; }
        public DateTime? RecorrenciaFim { get; set; }
        public string? EnderecoLocal { get; set; } = string.Empty;
        public TipoModalidade? Modalidade { get; set; }
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public TipoVinculo? Tipo { get; set; }
        public AutocompleteViewModel? CasoAtendimento { get; set; } = null!;
        public Guid Responsavel { get; set; }
    }

    public class AddEventoViewModelValidation : AbstractValidator<AddEventoViewModel>
    {
        public AddEventoViewModelValidation()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(500).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Título");

            RuleFor(x => x.DataInicio)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data de Início");

            RuleFor(x => x.DataFim)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data de Término");

            When(x => !x.DiaTodo, () =>
            {
                RuleFor(x => x.HoraInicio)
                    .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                    .WithName("Hora de Início");

                RuleFor(x => x.HoraFim)
                    .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                    .WithName("Hora de Término");
            });

            RuleFor(x => x.DiaTodo)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("DiaTodo");

            When(x => x.Recorrencia != null, () =>
            {
                RuleFor(x => x.RecorrenciaFim)
                    .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                    .WithName("Fim da Recorrência");
            });

            RuleFor(x => x.EnderecoLocal)
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Endereço ou Local");

            RuleFor(x => x.Alerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Alerta");

            RuleFor(x => x.TipoAlerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Tipo de Alerta");

            RuleFor(x => x.Observacao)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(2000).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Observação");

            RuleFor(x => x.Responsavel)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Responsável");
        }
    }

    public class UpdateEventoViewModel : AddEventoViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdateEventoViewModelValidation : AbstractValidator<UpdateEventoViewModel>
    {
        public UpdateEventoViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }

    public class AddAudienciaViewModel
    {
        public string Titulo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFim { get; set; }
        public int Alerta { get; set; }
        public TipoAlerta TipoAlerta { get; set; }
        public string? Forum { get; set; } = string.Empty;
        public string? Sala { get; set; } = string.Empty;
        public string? EnderecoLocal { get; set; } = string.Empty;
        public TipoModalidade? Modalidade { get; set; } = null;
        public string Observacao { get; set; } = string.Empty;
        public AutocompleteViewModel? Caso { get; set; } = null!;
        public Guid Responsavel { get; set; }
    }

    public class AddAudienciaViewModelValidation : AbstractValidator<AddAudienciaViewModel>
    {
        public AddAudienciaViewModelValidation()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(500).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Título");

            RuleFor(x => x.Data)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data");

            RuleFor(x => x.HoraInicio)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Hora de Início");

            RuleFor(x => x.HoraFim)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Hora de Término");

            RuleFor(x => x.Alerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Alerta");

            RuleFor(x => x.TipoAlerta)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Tipo de Alerta");

            RuleFor(x => x.Forum)
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Fórum");

            RuleFor(x => x.Sala)
                .MaximumLength(50).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Dala do Fórum");

            RuleFor(x => x.EnderecoLocal)
                .MaximumLength(150).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Endereço ou Local");

            RuleFor(x => x.Observacao)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .MaximumLength(2000).WithMessage("{PropertyName} deve ter no máximo {MaxLength}")
                .WithName("Observação");

            RuleFor(x => x.Caso)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Caso");

            RuleFor(x => x.Responsavel)
                .NotNull().WithMessage("{PropertyName} é obrigatório")
                .WithName("Responsável");
        }
    }

    public class UpdateAudienciaViewModel : AddAudienciaViewModel
    {
        public Guid Id { get; set; }
    }

    public class UpdateAudienciaViewModelValidation : AbstractValidator<UpdateAudienciaViewModel>
    {
        public UpdateAudienciaViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");
        }
    }

    public class AlterarDatasViewModel
    {
        public Guid Id { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime DataFim { get; set; }
        public DateTime HoraFim { get; set; }
        public bool DiaTodo { get; set; }
    }

    public class AlterarDatasViewModelValidation : AbstractValidator<AlterarDatasViewModel>
    {
        public AlterarDatasViewModelValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Código");

            RuleFor(x => x.DataInicio)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data de Início");

            RuleFor(x => x.DataFim)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Data de Término");

            RuleFor(x => x.HoraInicio)
                    .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                    .WithName("Hora de Início");

            RuleFor(x => x.HoraFim)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Hora de Término");

            RuleFor(x => x.DiaTodo)
                .NotEmpty().WithMessage("{PropertyName} é obrigatório")
                .WithName("Dia Todo");
        }
    }
}
