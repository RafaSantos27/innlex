using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Casos
{
    public class Processo : Entity, IAggregateRoot
    {
        protected Processo() { }

        public Processo(
            Caso caso,
            TipoInstancia? tipoInstancia,
            string numero,
            long? juizo,
            Vara? vara,
            Foro? foro,
            Acao? acao,
            string link,
            decimal? valorCausa,
            DateTime? dataDistribuicao,
            decimal? valorCondenacao)
        {
            Caso = caso;
            TipoInstancia = tipoInstancia;
            Numero = numero;
            Juizo = juizo;
            Vara = vara;
            Foro = foro;
            Acao = acao;
            Link = link;
            ValorCausa = valorCausa;
            DataDistribuicao = dataDistribuicao;
            ValorCondenacao = valorCondenacao;
        }

        public virtual Caso Caso { get; private set; } = null!;
        public TipoInstancia? TipoInstancia { get; private set; }
        public string Numero { get; private set; } = string.Empty;
        public long? Juizo { get; private set; }
        public virtual Vara? Vara { get; private set; }
        public virtual Foro? Foro { get; private set; }
        public virtual Acao? Acao { get; private set; }
        public string Link { get; private set; } = string.Empty;
        public decimal? ValorCausa { get; private set; }
        public DateTime? DataDistribuicao { get; private set; }
        public decimal? ValorCondenacao { get; private set; }

		public void UpdateData(
			TipoInstancia? tipoInstancia,
			string numero,
			long? juizo,
			Vara? vara,
			Foro? foro,
			Acao? acao,
			string link,
			decimal? valorCausa,
			DateTime? dataDistribuicao,
			decimal? valorCondenacao)
		{
			TipoInstancia = tipoInstancia;
			Numero = numero;
			Juizo = juizo;
			Vara = vara;
			Foro = foro;
			Acao = acao;
			Link = link;
			ValorCausa = valorCausa;
			DataDistribuicao = dataDistribuicao;
			ValorCondenacao = valorCondenacao;
		}

		public override ValidationResult Validar() => new ValidatorProcessoValido().Validate(this);
    }

    public class ValidatorProcessoValido : AbstractValidator<Processo>
    {
        public ValidatorProcessoValido()
        {
        }
    }
}
