using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Atendimentos
{
    public class Atendimento : Entity, IAggregateRoot
    {
        public Atendimento() { }

        public Atendimento(string assunto, 
                           Pessoa responsavel,
                           Caso? caso,
                           DateTime dataInicio,
                           SituacaoAtendimento status,
                           Prioridade prioridade)
        {
            Assunto = assunto;
            Responsavel = responsavel;
            Caso = caso;
            DataInicio = dataInicio;
            Status = status;
            Prioridade = prioridade;
            
            _atendimentoClientes = new();
            _atendimentoEtiquetas = new();
            _atendimentoTarefas = new();
            _anotacoes = new();
        }

        public string Assunto { get; private set; } = string.Empty;
        public virtual Pessoa Responsavel { get; private set; } = null!;
        public virtual Caso? Caso { get; private set; }
        public DateTime DataInicio { get; private set; }
        public SituacaoAtendimento Status { get; private set; }
        public Prioridade Prioridade { get; private set; }

        private readonly List<AtendimentoCliente> _atendimentoClientes = new();
        public IReadOnlyCollection<AtendimentoCliente> AtendimentoClientes => _atendimentoClientes;
        
        private readonly List<Anotacao> _anotacoes = new();
        public IReadOnlyCollection<Anotacao> Anotacoes => _anotacoes;
        
        private readonly List<Etiqueta> _atendimentoEtiquetas = new();
        public IReadOnlyCollection<Etiqueta> AtendimentoEtiquetas => _atendimentoEtiquetas;
        
        private readonly List<Tarefa> _atendimentoTarefas = new();
        public IReadOnlyCollection<Tarefa> AtendimentoTarefas => _atendimentoTarefas;

        private readonly List<Evento> _atendimentoEventos = new();
        public IReadOnlyCollection<Evento> AtendimentoEventos => _atendimentoEventos;

        public void AdicionarAtendimentoCliente(AtendimentoCliente atendimentoCliente) => _atendimentoClientes.Add(atendimentoCliente);

        public void RemoverAtendimentoCliente(Guid id)
        {
            var indice = _atendimentoClientes.FindIndex(x => x.Id == id);

            if (indice >= 0)
                _atendimentoClientes.RemoveAt(indice);
        }

        public void AdicionarAtendimentoEtiqueta(Etiqueta etiqueta) => _atendimentoEtiquetas.Add(etiqueta);

        public void AdicionarAnotacao(Anotacao anotacao) => _anotacoes.Add(anotacao);

        public void SetCaso(Caso caso) => Caso = caso;

        public void RemoveCaso() => Caso = null;

        public void SetResponsavel(Pessoa responsavel) => Responsavel = responsavel;

        public void AtualizarAtendimentoCliente(AtendimentoCliente atendimentoCliente)
        {
            var indice = _atendimentoClientes.FindIndex(x => x.Id == atendimentoCliente.Id);

            if (indice >= 0)
                _atendimentoClientes[indice] = atendimentoCliente;
        }

        public void UpdateDate(string assunto,
                               DateTime dataInicio,
                               SituacaoAtendimento status,
                               Prioridade prioridade)
        {
            Assunto = assunto;
            DataInicio = dataInicio;
            Status = status;
            Prioridade = prioridade;
        }

        public void Encerrar() => Status = SituacaoAtendimento.Encerrado;

        public void Reabrir() => Status = SituacaoAtendimento.EmAndamento;

        public override ValidationResult Validar() => new ValidatorsAtendimentoValido().Validate(this);
    }

    public class ValidatorsAtendimentoValido : AbstractValidator<Atendimento>
    {
        public ValidatorsAtendimentoValido()
        {
        }
    }
}
