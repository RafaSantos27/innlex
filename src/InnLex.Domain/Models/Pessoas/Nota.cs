using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class Nota : Entity, IAggregateRoot
    {
        protected Nota() { }

        public Nota(Pessoa pessoa, string titulo, string descricao, DateTime data)
        {
            Pessoa = pessoa;
            Titulo = titulo;
            Descricao = descricao;
            Data = data;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
        public string? Titulo { get; private set; } = string.Empty;
        public string? Descricao { get; private set; } = string.Empty;
        public DateTime Data { get; private set; }

        public void Update(string titulo, string descricao)
        {
            Titulo = titulo;
            Descricao = descricao;
        }

        public override ValidationResult Validar() => new ValidatorNotaValido().Validate(this);
    }

    public class ValidatorNotaValido : AbstractValidator<Nota>
    {
        public ValidatorNotaValido()
        {
            RuleFor(x => x.Titulo)
                .NotNull().WithMessage("O campo {PropertyName} é obrigatório")
                .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Título");

            RuleFor(x => x.Descricao)
                .NotNull().WithMessage("O campo {PropertyName} é obrigatório")
                .WithName("Descrição");

            RuleFor(x => x.Data)
                .NotNull().WithMessage("O campo {PropertyName} é obrigatório")
                .WithName("Data");
        }
    }
}
