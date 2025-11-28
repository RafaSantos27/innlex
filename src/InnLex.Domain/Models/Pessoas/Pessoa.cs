using FluentValidation;
using FluentValidation.Results;
using InnLex.Domain.Contracts;
using InnLex.Domain.Identity;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Equipes;

namespace InnLex.Domain.Models.Pessoas
{
    public class Pessoa : Entity, IAggregateRoot
    {
        protected Pessoa() { }

        public Pessoa(
            TipoPessoa tipoPessoa,
            string razaoSocial,
            string? nomeFantasia,
            TipoPerfil perfil)
        {
            TipoPessoa = tipoPessoa;
            RazaoSocial = razaoSocial;
            NomeFantasia = nomeFantasia;
            Perfil = perfil;

            _telefones = new();
            _emails = new();
            _sites = new();
            _enderecos = new();
            _credenciais = new();
            _casos = new();
            _casoClientes = new();
            _casoEnvolvidos = new();
            _casoAcessoEnvolvidos = new();
            _equipePessoas = new();
            _atendimentos = new();
            _tarefas = new();
            _prazos = new();
            _anotacoes = new();
            _notas = new();
        }

        public TipoPessoa TipoPessoa { get; private set; }
        public string RazaoSocial { get; private set; } = string.Empty;
        public string? NomeFantasia { get; private set; } = string.Empty;
        public TipoPerfil Perfil { get; private set; }
        public virtual Complemento Complemento { get; private set; } = null!;
        public virtual Documentacao Documentacao { get; private set; } = null!;


        private readonly List<Telefone> _telefones = new();
        public IReadOnlyCollection<Telefone> Telefones => _telefones;

        private readonly List<Email> _emails = new();
        public IReadOnlyCollection<Email> Emails => _emails;

        private readonly List<Site> _sites = new();
        public IReadOnlyCollection<Site> Sites => _sites;

        private readonly List<Endereco> _enderecos = new();
        public IReadOnlyCollection<Endereco> Enderecos => _enderecos;

        private readonly List<Credencial> _credenciais = new();
        public IReadOnlyCollection<Credencial> Credenciais => _credenciais;

        private readonly List<Caso> _casos = new();
        public virtual IReadOnlyCollection<Caso> Casos => _casos;

        private readonly List<CasoCliente> _casoClientes = new();
        public virtual IReadOnlyCollection<CasoCliente> CasoClientes => _casoClientes;

        private readonly List<CasoEnvolvido> _casoEnvolvidos = new();
        public virtual IReadOnlyCollection<CasoEnvolvido> CasoEnvolvidos => _casoEnvolvidos;

        private readonly List<CasoAcessoEnvolvido> _casoAcessoEnvolvidos = new();
        public virtual IReadOnlyCollection<CasoAcessoEnvolvido> CasoAcessoEnvolvidos => _casoAcessoEnvolvidos;

        private readonly List<EquipePessoa> _equipePessoas = new();
        public virtual IReadOnlyCollection<EquipePessoa> EquipePessoas => _equipePessoas;

        public virtual List<Atendimento> _atendimentos { get; private set; } = new();
        public virtual IReadOnlyCollection<Atendimento> Atendimentos => _atendimentos;

        private readonly List<Tarefa> _tarefas = new();
        public virtual IReadOnlyCollection<Tarefa> Tarefas => _tarefas;

        private readonly List<Prazo> _prazos = new();
        public virtual IReadOnlyCollection<Prazo> Prazos => _prazos;

        private readonly List<Nota> _notas = new();
        public virtual IReadOnlyCollection<Nota> Notas => _notas;

        public virtual ApplicationUser? Usuario { get; private set; }

        public virtual List<Anotacao> _anotacoes { get; private set; } = new();
        public virtual IReadOnlyCollection<Anotacao> Anotacoes => _anotacoes;

        public void AdicionarTelefone(Telefone telefone) => _telefones.Add(telefone);

        public void LimparTelefones() => _telefones.Clear();

        public void AdicionarEmail(Email email) => _emails.Add(email);

        public void LimparEmails() => _emails.Clear();

        public void AdicionarSite(Site site) => _sites.Add(site);

        public void LimparSites() => _sites.Clear();

        public void AdicionarEndereco(Endereco endereco) => _enderecos.Add(endereco);

        public void LimparEnderecos() => _enderecos.Clear();

        public void AdicionarCredencial(Credencial credencial) => _credenciais.Add(credencial);

        public void LimparCredenciais() => _credenciais.Clear();

        public void AdicionarNota(Nota nota) => _notas.Add(nota);

        public void RemoveverNota(Nota nota) => _notas.Remove(nota);

        public void LimparNotas() => _notas.Clear();

        public void SetComplemento(Complemento complemento) => Complemento = complemento;

		public void SetDocumentacao(Documentacao documentacao) => Documentacao = documentacao;

        public void UpdateData(
            TipoPessoa tipoPessoa,
            string razaoSocial,
            string? nomeFantasia,
            TipoPerfil perfil)
        {
            TipoPessoa = tipoPessoa;
            RazaoSocial = razaoSocial;
            NomeFantasia = nomeFantasia;
            Perfil = perfil;
        }

        public override ValidationResult Validar() => new ValidatorPessoaValido().Validate(this);
    }

    public class ValidatorPessoaValido : AbstractValidator<Pessoa>
    {
        public ValidatorPessoaValido()
        {
            When(x => x.TipoPessoa == TipoPessoa.Fisica, () =>
            {
                RuleFor(x => x.RazaoSocial)
                    .NotEmpty().WithMessage("O campo {PropertyName} deve ser informado")
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Nome");
            }).Otherwise(() =>
            {
                RuleFor(x => x.RazaoSocial)
                    .NotEmpty().WithMessage("O campo {PropertyName} deve ser informado")
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Razão Social");
            });

            When(x => x.TipoPessoa == TipoPessoa.Fisica, () =>
            {
                RuleFor(x => x.NomeFantasia)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Nome Fantasia");
            }).Otherwise(() =>
            {
                RuleFor(x => x.NomeFantasia)
                    .MaximumLength(100).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres")
                    .WithName("Apelido");
            });

            RuleFor(x => x.Perfil)
                .NotNull().WithMessage("O campo {PropertyName} deve ser informado")
                .WithName("Perfil");

            RuleForEach(x => x.Telefones).SetValidator(new ValidatorsTelefoneValido());

            RuleForEach(x => x.Emails).SetValidator(new ValidatorEmailValido());

            RuleForEach(x => x.Sites).SetValidator(new ValidatorSiteValido());

            RuleForEach(x => x.Enderecos).SetValidator(new ValidatorEnderecoValido());

            RuleFor(x => x.Complemento).SetValidator(new ValidatorComplementoValido());

            RuleFor(x => x.Documentacao).SetValidator(new ValidatorDocumentacaoValido());

            RuleForEach(x => x.Credenciais).SetValidator(new ValidatorCredencialValido());

            RuleForEach(x => x.Notas).SetValidator(new ValidatorNotaValido());
        }
    }
}
