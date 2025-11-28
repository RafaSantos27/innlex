using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Casos
{
    public class CasoEnvolvido : Entity, IAggregateRoot
    {
        protected CasoEnvolvido() { }

        public CasoEnvolvido(Caso caso, Pessoa pessoa, Qualificacao? qualificacao)
        {
            Caso = caso;
            Pessoa = pessoa;
            Qualificacao = qualificacao;
        }

        public virtual Caso Caso { get; private set; } = null!;
        public virtual Pessoa Pessoa { get; private set; } = null!;
        public virtual Qualificacao? Qualificacao { get; private set; }

		public void UpdateData(Pessoa pessoa, Qualificacao? qualificacao)
		{
			Pessoa = pessoa;
			Qualificacao = qualificacao;
		}

		public override ValidationResult Validar() => new ValidatorCasoEnvolvidoValido().Validate(this);
    }

    public class ValidatorCasoEnvolvidoValido : AbstractValidator<CasoEnvolvido>
    {
        public ValidatorCasoEnvolvidoValido()
        {
        }
    }
}
