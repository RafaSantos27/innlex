using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Casos
{
    public class Pasta : Entity, IAggregateRoot
    {
        protected Pasta() { }

        public Pasta(string nome)
        {
            Nome = nome;
            _casos = new();
        }

        public string Nome { get; private set; } = string.Empty;

        private readonly List<Caso> _casos = new();
        public IReadOnlyCollection<Caso> Casos => _casos;

        public void Update(string nome)
        {
            Nome = nome;
        }

        public override ValidationResult Validar() => new ValidatorPastaValido().Validate(this);
    }

    public class ValidatorPastaValido : AbstractValidator<Pasta>
    {
        public ValidatorPastaValido()
        {
        }
    }
}
