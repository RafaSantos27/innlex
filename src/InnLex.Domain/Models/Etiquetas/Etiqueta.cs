using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Agenda.Audiencia;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;

namespace InnLex.Domain.Models.Etiquetas
{
    public class Etiqueta : Entity, IAggregateRoot
    {
        protected Etiqueta() { }

        public Etiqueta(string nome, string cor, bool mostrarEmTodosRecursos, List<Recurso>? recursos)
        {
            Nome = nome;
            Cor = cor;
            MostrarEmTodosRecursos = mostrarEmTodosRecursos;

            _recursos = recursos;
            _recursos = recursos ?? new();
            _casos = new();
            _atendimentos = new();
            _tarefas = new();
            _prazos = new();
        }

        public string Nome { get; private set; } = string.Empty;
        public string Cor { get; private set; } = string.Empty;
        public bool MostrarEmTodosRecursos { get; private set; }

        private List<Recurso>? _recursos;
        public ICollection<Recurso>? Recursos => _recursos;

        private readonly List<Caso> _casos = new();
        public virtual IReadOnlyCollection<Caso> Casos => _casos;

        private readonly List<Atendimento> _atendimentos = new();
        public virtual IReadOnlyCollection<Atendimento> Atendimentos => _atendimentos;

        private readonly List<Tarefa> _tarefas = new();
        public virtual IReadOnlyCollection<Tarefa> Tarefas => _tarefas;

        public readonly List<Prazo> _prazos = new();
        public virtual IReadOnlyCollection<Prazo> Prazos => _prazos;

        public readonly List<Evento> _eventos = new();
        public virtual IReadOnlyCollection<Evento> Eventos => _eventos;

        public readonly List<Audiencia> _audiencias = new();
        public virtual IReadOnlyCollection<Audiencia> Audiencias => _audiencias;

        public void Update(string nome, string cor, bool mostrarEmTodosRecursos, List<Recurso>? recursos)
        {
            Nome = nome;
            Cor = cor;
            MostrarEmTodosRecursos = mostrarEmTodosRecursos;
            _recursos = recursos;
        }

        public override ValidationResult Validar() => new ValidatorEtiquetaValido().Validate(this);
    }

    public class ValidatorEtiquetaValido : AbstractValidator<Etiqueta>
    {
        public ValidatorEtiquetaValido()
        {
            
        }
    }
}
