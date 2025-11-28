using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Agenda.Audiencia;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Casos
{
    public class Caso : Entity, IAggregateRoot
    {
        protected Caso() {}

        public Caso(
            Pasta? pasta,
            string titulo,
            string descricao,
            string observacao,
            Pessoa responsavel,
            TipoAcesso tipoAcesso)
        {
            Pasta = pasta;
            Titulo = titulo;
            Descricao = descricao;
            Observacao = observacao;
            Responsavel = responsavel;
            TipoAcesso = tipoAcesso;

            _casoEtiquetas = new();
            _casoClientes = new();
            _casoEnvolvidos = new();
            _casoAcessoEnvolvidos = new();
            _casoTarefas = new();
            _atendimentos = new();
            _casoPrazos = new();
        }

        public virtual Pasta? Pasta { get; private set; } = null!;
        public string Titulo { get; private set; } = string.Empty;
        public string Descricao { get; private set; } = string.Empty;
        public string Observacao { get; private set; } = string.Empty;
        public virtual Pessoa Responsavel { get; private set; } = null!;
        public TipoAcesso TipoAcesso { get; private set; }
        public virtual Processo? Processo { get; private set; }

        private readonly List<Etiqueta> _casoEtiquetas  = new();
        public IReadOnlyCollection<Etiqueta> CasoEtiquetas => _casoEtiquetas;

        private readonly List<CasoCliente> _casoClientes = new();
        public IReadOnlyCollection<CasoCliente> CasoClientes => _casoClientes;

        private readonly List<CasoEnvolvido> _casoEnvolvidos = new();
        public IReadOnlyCollection<CasoEnvolvido> CasoEnvolvidos => _casoEnvolvidos;

        private readonly List<CasoAcessoEnvolvido> _casoAcessoEnvolvidos = new();
        public IReadOnlyCollection<CasoAcessoEnvolvido> CasoAcessoEnvolvidos => _casoAcessoEnvolvidos;

        private readonly List<Tarefa> _casoTarefas = new();
        public IReadOnlyCollection<Tarefa> CasoTarefas => _casoTarefas;

        private readonly List<Prazo> _casoPrazos = new();
        public IReadOnlyCollection<Prazo> CasoPrazos => _casoPrazos;

        private readonly List<Evento> _casoEventos = new();
        public IReadOnlyCollection<Evento> CasoEventos => _casoEventos;

        private readonly List<Audiencia> _casoAudiencias = new();
        public IReadOnlyCollection<Audiencia> CasoAudiencias => _casoAudiencias;

        private readonly List<Atendimento> _atendimentos = new();
        public IReadOnlyCollection<Atendimento> Atendimentos => _atendimentos;

        public void AdicionarCasoEtiqueta(Etiqueta etiqueta) => _casoEtiquetas.Add(etiqueta);

        public void AdicionarCasoCliente(CasoCliente casoCliente) => _casoClientes.Add(casoCliente);

		public void AtualizarCasoCliente(CasoCliente casoCliente)
        {
            var indice = _casoClientes.FindIndex(x => x.Id == casoCliente.Id);

            if (indice >= 0)
                _casoClientes[indice] = casoCliente;
        }

		public void RemoverCasoCliente(Guid id)
        {
            var indice = _casoClientes.FindIndex(x => x.Id == id);

            if (indice > 0)
                _casoClientes.RemoveAt(indice);
        }

		public void AdicionarCasoEnvolvido(CasoEnvolvido casoEnvolvido) => _casoEnvolvidos.Add(casoEnvolvido);

		public void AtualizarCasoEnvolvido(CasoEnvolvido casoEnvolvido)
		{
			var indice = _casoEnvolvidos.FindIndex(x => x.Id == casoEnvolvido.Id);

			if (indice >= 0)
				_casoEnvolvidos[indice] = casoEnvolvido;
		}

		public void RemoverCasoEnvolvido(Guid id)
		{
			var indice = _casoEnvolvidos.FindIndex(x => x.Id == id);

			if (indice > 0)
				_casoEnvolvidos.RemoveAt(indice);
		}

		public void SetPasta(Pasta? pasta) => Pasta = pasta;

		public void SetProcesso(Processo processo) => Processo = processo;

		public void UpdateData(
			Pasta? pasta,
			string titulo,
			string descricao,
			string observacao,
			Pessoa responsavel,
			TipoAcesso tipoAcesso)
		{
			Pasta = pasta;
			Titulo = titulo;
			Descricao = descricao;
			Observacao = observacao;
			Responsavel = responsavel;
			TipoAcesso = tipoAcesso;
		}

		public override ValidationResult Validar() => new ValidatorCasoValido().Validate(this);

    }

    public class ValidatorCasoValido : AbstractValidator<Caso>
    {
        public ValidatorCasoValido()
        {
        }
    }
}
