using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Agenda.Tarefas
{
    public class Tarefa : Entity, IAggregateRoot
    {
        protected Tarefa() { }

        public Tarefa(string descricao,
                      DateTime data,
                      TipoVinculo? tipo,
                      TipoPrioridade prioridade,
                      TipoRecorrencia? recorrencia,
                      DateTime? recorrenciaFim,
                      Caso? caso,
                      Atendimento? atendimento,
                      Pessoa responsavel)
        {
            Descricao = descricao;
            Data = data;
            Tipo = tipo;
            Recorrencia = recorrencia;
            RecorrenciaFim = recorrenciaFim;
            RecorrenciaReferencia = recorrencia != null ? Id : null;
            Prioridade = prioridade;
            Caso = caso;
            Atendimento = atendimento;
            Responsavel = responsavel;

            _tarefaEtiquetas = new();
        }

        public string Descricao { get; private set; } = string.Empty;
        public DateTime Data { get; private set; }
        public TipoVinculo? Tipo { get; private set; }
        public TipoPrioridade Prioridade { get; private set; }
        public TipoRecorrencia? Recorrencia { get; private set; }
        public DateTime? RecorrenciaFim { get; private set; }
        public Guid? RecorrenciaReferencia { get; private set; }
        public virtual Caso? Caso { get; private set; }
        public virtual Atendimento? Atendimento { get; private set; }
        public virtual Pessoa Responsavel { get; private set; } = null!;

        private readonly List<Etiqueta> _tarefaEtiquetas = new();
        public IReadOnlyCollection<Etiqueta> TarefaEtiqueta => _tarefaEtiquetas;

        public void Update(string descricao,
                      DateTime data,
                      TipoVinculo? tipo,
                      TipoPrioridade prioridade,
                      Caso? caso,
                      Atendimento? atendimento,
                      Pessoa responsavel)
        {
            Descricao = descricao;
            Data = data;
            Tipo = tipo;
            Prioridade = prioridade;
            Caso = caso;
            Atendimento = atendimento;
            Responsavel = responsavel;
        }

        public void Update(DateTime data) => Data = data;

        public void DefineRecorrenciaReferencia(Guid id) => RecorrenciaReferencia = id;

        public void AdicionarTarefaEtiqueta(Etiqueta etiqueta) => _tarefaEtiquetas.Add(etiqueta);

        public static Tarefa Copiar(Tarefa tarefa, DateTime data)
        {
            var novaTarefa = new Tarefa(
                tarefa.Descricao,
                data,
                tarefa.Tipo,
                tarefa.Prioridade,
                tarefa.Recorrencia,
                tarefa.RecorrenciaFim,
                tarefa.Caso,
                tarefa.Atendimento,
                tarefa.Responsavel);

            if (tarefa.RecorrenciaReferencia != null)
                novaTarefa.DefineRecorrenciaReferencia((Guid)tarefa.RecorrenciaReferencia);

            return novaTarefa;
        }

        public override ValidationResult Validar() => new ValidatorsTarefaValido().Validate(this);
    }

    public class ValidatorsTarefaValido : AbstractValidator<Tarefa>
    {
        public ValidatorsTarefaValido()
        {
        }
    }
}
