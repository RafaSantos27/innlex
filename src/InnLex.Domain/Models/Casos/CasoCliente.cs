using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Casos
{
    public class CasoCliente : Entity, IAggregateRoot
    {
        protected CasoCliente() { }

        public CasoCliente(Caso caso, Pessoa pessoa, Qualificacao? qualificacao, bool principal)
        {
            Caso = caso;
            Pessoa = pessoa;
            Qualificacao = qualificacao;
            Principal = principal;
        }

        public virtual Caso Caso { get; private set; } = null!;
        public virtual Pessoa Pessoa { get; private set; } = null!;
        public virtual Qualificacao? Qualificacao { get; private set; }
        public bool Principal { get; private set; }

        public void UpdateData(Pessoa pessoa, Qualificacao? qualificacao)
		{
			Pessoa = pessoa;
			Qualificacao = qualificacao;
		}

        public void DefinePrincipal(bool principal) => Principal = principal;

		public override ValidationResult Validar() => new ValidatorCasoClienteValido().Validate(this);
    }

    public class ValidatorCasoClienteValido : AbstractValidator<CasoCliente>
    {
        public ValidatorCasoClienteValido()
        {
        }
    }
}
