using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Casos
{
    public class Vara : Entity, IAggregateRoot
    {
        protected Vara() { }

        public Vara(string nome)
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

        public override ValidationResult Validar() => new ValidatorVaraValido().Validate(this);
    }

    public class ValidatorVaraValido : AbstractValidator<Vara>
    {
        public ValidatorVaraValido()
        {
        }
    }
}
