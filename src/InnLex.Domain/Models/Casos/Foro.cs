using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Casos
{
    public class Foro : Entity, IAggregateRoot
    {
        protected Foro() { }

        public Foro(string nome)
        {
            Nome = nome;
            _processos = new();
        }

        public string Nome { get; private set; } = string.Empty;

        private readonly List<Processo> _processos = new();
        public virtual IReadOnlyCollection<Processo> Processos => _processos;

        public void Update(string nome)
        {
            Nome = nome;
        }

        public override ValidationResult Validar() => new ValidatorForoValido().Validate(this);
    }

    public class ValidatorForoValido : AbstractValidator<Foro>
    {
        public ValidatorForoValido()
        {
        }
    }
}
