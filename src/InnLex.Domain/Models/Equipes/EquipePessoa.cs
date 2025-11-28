using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Equipes
{
    public class EquipePessoa : Entity, IAggregateRoot
    {
        protected EquipePessoa() { }

        public EquipePessoa(Equipe equipe, Pessoa pessoa)
        {
            Equipe = equipe;
            Pessoa = pessoa;
        }

        public virtual Equipe Equipe { get; private set; } = null!;
        public virtual Pessoa Pessoa { get; private set; } = null!;

        public override ValidationResult Validar() => new ValidatorEquipePessoaValido().Validate(this);
    }

    public class ValidatorEquipePessoaValido : AbstractValidator<EquipePessoa>
    {
        public ValidatorEquipePessoaValido()
        {
            
        }
    }
}
