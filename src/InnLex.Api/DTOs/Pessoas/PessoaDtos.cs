using InnLex.Data.Query.Attributes;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.Extensions;

namespace InnLex.Api.Dtos.Pessoas
{
    [AttributeQueryAlias("P")]
    public class PessoaListDto : EntityDto
    {
        public TipoPessoa TipoPessoa { get; set; }

        [AttributeEnumReference(nameof(TipoPessoa))]
        public string TipoPessoaDescricao { get; set; } = string.Empty;

        public string RazaoSocial { get; set; } = string.Empty;

        public TipoTelefone TipoTelefone { get; set; }

        [AttributeEnumReference(nameof(TipoTelefone))]
        public string TipoTelefoneDescricao { get; set; } = string.Empty;

        public string Telefone { get; set; } = string.Empty;

        public TipoEmail TipoEmail { get; set; }

        [AttributeEnumReference(nameof(TipoEmail))]
        public string TipoEmailDescricao { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Cpf { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }

    public class PessoaDto : EntityDto
    {
        public TipoPessoa TipoPessoa { get; set; }
        public string TipoPessoaDescricao => TipoPessoa.GetName();
        public string RazaoSocial { get; set; } = string.Empty;
        public string? NomeFantasia { get; set; } = string.Empty;
        public TipoPerfil Perfil { get; set; }
        public string PerfilDescricao => Perfil.GetName();
        public ComplementoDto Complemento { get; set; } = null!;
        public DocumentacaoDto Documentacao { get; set; } = null!;
        public List<TelefoneDto> Telefones { get; set; } = new();
        public List<EmailDto> Emails { get; set; } = new();
        public List<SiteDto> Sites { get; set; } = new();
        public List<EnderecoDto> Enderecos { get; set; } = new();
        public List<CredencialDto> Credenciais { get; set; } = new();

        public static PessoaDto FromModel(Pessoa model) => new()
        {
            Id = model.Id,
            TipoPessoa = model.TipoPessoa,
            RazaoSocial = model.RazaoSocial,
            NomeFantasia = model.NomeFantasia,
            Perfil = model.Perfil,
            Complemento = ComplementoDto.FromModel(model.Complemento),
            Documentacao = DocumentacaoDto.FromModel(model.Documentacao),
            Telefones = model.Telefones.Select(x => TelefoneDto.FromModel(x)).ToList(),
            Emails = model.Emails.Select(x => EmailDto.FromModel(x)).ToList(),
            Sites = model.Sites.Select(x => SiteDto.FromModel(x)).ToList(),
            Enderecos = model.Enderecos.Select(x => EnderecoDto.FromModel(x)).ToList(),
            Credenciais = model.Credenciais.Select(x => CredencialDto.FromModel(x)).ToList()
        };
    }

    public class ComplementoDto :  EntityDto
    {
        public DateTime? Nascimento { get; set; }
        public string? Empresa { get; set; } = string.Empty;
        public string? Profissao { get; set; } = string.Empty;
        public string? AtividadeEconomica { get; set; } = string.Empty;
        public string? EstadoCivil { get; set; } = string.Empty;
        public Tratamento? Tratamento { get; set; }
        public string? TratamentoDescricao => Tratamento?.GetName();
        public string? Codigo { get; set; } = string.Empty;
        public string? NomePai { get; set; } = string.Empty;
        public string? NomeMae { get; set; } = string.Empty;
        public string? Naturalidade { get; set; } = string.Empty;
        public string? Nacionalidade { get; set; } = string.Empty;
        public string? Comentarios { get; set; } = string.Empty;
        public ContaBancariaDto ContaBancaria { get; set; } = null!;

        public static ComplementoDto FromModel(Complemento model) => new()
        {
            Id = model.Id,
            Nascimento = model.Nascimento,
            Empresa = model.Empresa,
            Profissao = model.Profissao,
            AtividadeEconomica = model.AtividadeEconomica,
            EstadoCivil = model.EstadoCivil,
            Tratamento = model.Tratamento,
            Codigo = model.Codigo,
            NomePai = model.NomePai,
            NomeMae = model.NomeMae,
            Naturalidade = model.Naturalidade,
            Nacionalidade = model.Nacionalidade,
            Comentarios = model.Comentarios,
            ContaBancaria = ContaBancariaDto.FromModel(model.ContaBancaria)
        };
    }

    public class ContaBancariaDto : EntityDto
    {
        public TipoContaBancaria? TipoContaBancaria { get; private set; }
        public string? TipoContaBancariaDescricao => TipoContaBancaria?.GetName();
        public string? Banco { get; private set; } = string.Empty;
        public string? Agencia { get; private set; } = string.Empty;
        public string? Conta { get; private set; } = string.Empty;
        public string? Pix { get; private set; } = string.Empty;

        public static ContaBancariaDto FromModel(ContaBancaria model) => new()
        {
            Id = model.Id,
            TipoContaBancaria = model.TipoContaBancaria,
            Banco = model.Banco,
            Agencia = model.Agencia,
            Conta = model.Conta,
            Pix = model.Pix
        };
    }

    public class DocumentacaoDto : EntityDto
    {
        public string? InscricaoFederal { get; set; } = string.Empty;
        public string? InscricaoEstadual { get; set; } = string.Empty;
        public string? InscricaoMunicipal { get; set; } = string.Empty;
        public bool? OptanteSimples { get; set; }
        public string? Rg { get; set; } = string.Empty;
        public string? Ctps { get; set; } = string.Empty;
        public string? Pis { get; set; } = string.Empty;
        public string? TituloEleitor { get; set; } = string.Empty;
        public string? Cnh { get; set; } = string.Empty;
        public string? Passaporte { get; set; } = string.Empty;
        public string? CertidaoReservista { get; set; } = string.Empty;

        public static DocumentacaoDto FromModel(Documentacao model) => new()
        {
            Id = model.Id,
            InscricaoFederal = model.InscricaoFederal,
            InscricaoEstadual = model.InscricaoEstadual,
            InscricaoMunicipal = model.InscricaoMunicipal,
            OptanteSimples = model.OptanteSimples,
            Rg = model.Rg,
            Ctps = model.Ctps,
            Pis = model.Pis,
            TituloEleitor = model.TituloEleitor,
            Cnh = model.Cnh,
            Passaporte = model.Passaporte,
            CertidaoReservista = model.CertidaoReservista
        };
    }

    public class TelefoneDto : EntityDto
    {
        public TipoTelefone? TipoTelefone { get; set; }
        public string? TipoTelefoneDescricao => TipoTelefone?.GetName();
        public string? Numero { get; set; } = string.Empty;
        public string? Operadora { get; set; } = string.Empty;

        public static TelefoneDto FromModel(Telefone model) => new()
        {
            Id = model.Id,
            TipoTelefone = model.TipoTelefone,
            Numero = model.Numero,
            Operadora = model.Operadora
        };
    }

    public class EmailDto : EntityDto
    {
        public TipoEmail? TipoEmail { get; set; }
        public string? TipoEmailDescricao => TipoEmail?.GetName();
        public string? Valor { get; set; } = string.Empty;

        public static EmailDto FromModel(Email model) => new()
        {
            Id = model.Id,
            TipoEmail = model.TipoEmail,
            Valor = model.Valor
        };
    }

    public class SiteDto : EntityDto
    {
        public string? Valor { get; set; } = string.Empty;

        public static SiteDto FromModel(Site model) => new()
        {
            Id = model.Id,
            Valor = model.Valor
        };
    }

    public class EnderecoDto : EntityDto
    {
        public TipoEndereco? TipoEndereco { get; set; }
        public string? TipoEnderecoDescricao => TipoEndereco?.GetName();
        public string? Cep { get; set; } = string.Empty;
        public string? Logradouro { get; set; } = string.Empty;
        public string? Numero { get; set; } = string.Empty;
        public string? Complemento { get; set; } = string.Empty;
        public string? Bairro { get; set; } = string.Empty;
        public string? Cidade { get; set; } = string.Empty;
        public string? Uf { get; set; } = string.Empty;

        public static EnderecoDto FromModel(Endereco model) => new()
        {
            Id = model.Id,
            TipoEndereco = model.TipoEndereco,
            Cep = model.Cep,
            Logradouro = model.Logradouro,
            Numero = model.Numero,
            Complemento = model.Complemento,
            Bairro = model.Bairro,
            Cidade = model.Cidade,
            Uf = model.Uf
        };
    }

    public class CredencialDto : EntityDto
    {
        public string? Descricao { get; set; } = string.Empty;
        public string? Usuario { get; set; } = string.Empty;
        public string? Senha { get; set; } = string.Empty;
        public string? Comentarios { get; set; } = string.Empty;

        public static CredencialDto FromModel(Credencial model) => new()
        {
            Id = model.Id,
            Descricao = model.Descricao,
            Usuario = model.Usuario,
            Senha = model.Senha,
            Comentarios = model.Comentarios
        };
    }

    public class NotaDto : EntityFullDto
    {
        public string? Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }

        public static NotaDto FromModel(Nota model) => new()
        {
            Id = model.Id,
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            Data = model.Data,

            CriadoEm = model.CriadoEm,
            CriadoPorId = model.CriadoPorId,
            CriadoPor = model.CriadoPor?.Pessoa.RazaoSocial,
            AlteradoEm = model.AlteradoEm,
            AlteradoPorId = model.AlteradoPorId ?? Guid.Empty,
            AlteradoPor = model.AlteradoPor != null ? model.AlteradoPor?.Pessoa.RazaoSocial : null
        };
    }
}
