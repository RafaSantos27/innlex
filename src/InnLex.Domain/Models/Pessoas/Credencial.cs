using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;

namespace InnLex.Domain.Models.Pessoas
{
    public class Credencial : Entity, IAggregateRoot
    {
        protected Credencial() { }

        public Credencial(Pessoa pessoa, string? descricao, string? usuario, string? senha, string? comentarios)
        {
            Pessoa = pessoa;
            Descricao = descricao;
            Usuario = usuario;
            Senha = senha;
            Comentarios = comentarios;
        }

        public virtual Pessoa Pessoa { get; private set; } = null!;
        public string? Descricao { get; private set; } = string.Empty;
        public string? Usuario { get; private set; } = string.Empty;
        public string? Senha { get; private set; } = string.Empty;
        public string? Comentarios { get; private set; } = string.Empty;
        
        public override ValidationResult Validar() => new ValidatorCredencialValido().Validate(this);
    }

    public class ValidatorCredencialValido : AbstractValidator<Credencial>
    {
        public ValidatorCredencialValido()
        {
            RuleFor(x => x.Descricao)
                .MaximumLength(30).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Descrição");

            RuleFor(x => x.Usuario)
                .MaximumLength(150).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Usuário");

            RuleFor(x => x.Senha)
                .MaximumLength(50).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Senha");

            RuleFor(x => x.Comentarios)
                .MaximumLength(250).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                .WithName("Comentários");
        }
    }
}
