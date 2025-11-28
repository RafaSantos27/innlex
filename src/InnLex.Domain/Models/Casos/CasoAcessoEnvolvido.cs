using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Equipes;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Casos
{
    public class CasoAcessoEnvolvido : Entity, IAggregateRoot
    {
        protected CasoAcessoEnvolvido() { }

        public CasoAcessoEnvolvido(Caso caso, Pessoa pessoa, Equipe equipe)
        {
            Caso = caso;
            Pessoa = pessoa;
            Equipe = equipe;
        }

        public virtual Caso Caso { get; private set; } = null!;
        public virtual Pessoa Pessoa { get; private set; } = null!;
        public virtual Equipe Equipe { get; private set; } = null!;

        public override ValidationResult Validar() => new ValidatorCasoAcessoEnvolvidoValido().Validate(this);
    }

    public class ValidatorCasoAcessoEnvolvidoValido : AbstractValidator<CasoAcessoEnvolvido>
    {
        public ValidatorCasoAcessoEnvolvidoValido()
        {
        }
    }
}
