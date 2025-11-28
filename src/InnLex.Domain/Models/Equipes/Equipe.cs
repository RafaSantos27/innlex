using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Casos;

namespace InnLex.Domain.Models.Equipes
{
    public class Equipe : Entity, IAggregateRoot
    {
        protected Equipe() { }

        public Equipe(string nome)
        {
            Nome = nome;

            _equipePessoas = new();
            _casoAcessoEnvolvidos = new();
        }

        public string Nome { get; private set; } = string.Empty;

        private readonly List<EquipePessoa> _equipePessoas = new();
        public IReadOnlyCollection<EquipePessoa> EquipePessoas => _equipePessoas;

        private readonly List<CasoAcessoEnvolvido> _casoAcessoEnvolvidos = new();
        public IReadOnlyCollection<CasoAcessoEnvolvido> CasoAcessoEnvolvidos => _casoAcessoEnvolvidos;

        public override ValidationResult Validar() => new ValidatorEquipeValido().Validate(this);
    }

    public class ValidatorEquipeValido : AbstractValidator<Equipe>
    {
        public ValidatorEquipeValido()
        {
            
        }
    }
}
