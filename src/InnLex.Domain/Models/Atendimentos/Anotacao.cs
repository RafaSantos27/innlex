using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Models.Pessoas;

namespace InnLex.Domain.Models.Atendimentos
{
    public class Anotacao : Entity, IAggregateRoot
    {
        public Anotacao() { }

        public Anotacao(string descricao, DateTime data, bool privado, Pessoa responsavel, Atendimento atendimento)
        {
            Descricao = descricao;
            Data = data;
            Privado = privado;
            Responsavel = responsavel;
            Atendimento = atendimento;
        }

        public string Descricao { get; private set; } = string.Empty;
        public DateTime Data { get; private set; }
        public bool Privado { get; private set; }
        public virtual Pessoa Responsavel { get; private set; } = null!;
        public virtual Atendimento Atendimento { get; private set; } = null!;

        public void Update(string descricao, DateTime data, bool privado)
        {
            Descricao = descricao;
            Data = data;
            Privado = privado;
        }

        public override ValidationResult Validar() => new ValidatorAnotacaoValido().Validate(this);
    }

    public class ValidatorAnotacaoValido : AbstractValidator<Anotacao>
    {
        public ValidatorAnotacaoValido()
        {
        }
    }
}
