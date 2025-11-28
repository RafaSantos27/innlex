using InnLex.Data.Query.Attributes;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.Extensions;

namespace InnLex.Api.Dtos.Casos
{
    [AttributeQueryAlias("C")]
    public class CasoListDto : EntityDto
    {
        public bool Processo { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public Guid ClienteId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Pasta { get; set; } = string.Empty;
        public string ProcessoNumero { get; set; } = string.Empty;
    }

    public class CasoDto : EntityDto
    {
        public bool Processo { get; set; }
        public string? ProcessoNumero { get; set; } = null;
        public CasoPastaDto? Pasta { get; set; }
        public List<CasoClienteDto> Clientes = new();
        public List<CasoEnvolvidoDto>? Envolvidos = null;
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public Guid ResponsavelId { get; set; }
        public string Responsavel { get; set; } = string.Empty;
        public TipoAcesso TipoAcesso { get; set; }
        public string TipoAcessoDescricao { get; set; } = string.Empty;
        public TipoInstancia? TipoInstancia { get; set; }
        public string? TipoInstanciaDescricao { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public long? Juizo { get; set; }
        public CasoVaraDto? Vara { get; set; }
        public CasoForoDto? Foro { get; set; }
        public AcaoDto? Acao { get; set; }
        public string Link { get; set; } = string.Empty;
        public decimal? ValorCausa { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public decimal? ValorCondenacao { get; set; }

        public static CasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Processo = model.Processo != null,
            ProcessoNumero = model.Processo?.Numero ?? "",
            Pasta = model.Pasta != null ?CasoPastaDto.FromModel(model.Pasta) : null,
            Clientes = model.CasoClientes?.Select(x => CasoClienteDto.FromModel(x)).ToList() ?? new(),
            Envolvidos = model.CasoEnvolvidos?.Select(x => CasoEnvolvidoDto.FromModel(x)).ToList() ?? new(),
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            Observacao = model.Observacao,
            ResponsavelId = model.Responsavel.Id,
            Responsavel = model.Responsavel.RazaoSocial,
            TipoAcesso = model.TipoAcesso,
            TipoAcessoDescricao = model.TipoAcesso.GetName(),
            TipoInstancia = model.Processo?.TipoInstancia,
            TipoInstanciaDescricao = model.Processo?.TipoInstancia?.GetName(),
            Numero = model.Processo?.Numero ?? "",
            Juizo = model.Processo?.Juizo,
            Vara = model.Processo?.Vara != null ? CasoVaraDto.FromModel(model.Processo.Vara) : null,
            Foro = model.Processo?.Foro != null ? CasoForoDto.FromModel(model.Processo.Foro): null,
            Acao = model.Processo?.Acao != null ? AcaoDto.FromModel(model.Processo.Acao) : null,
            Link = model.Processo?.Link ?? "",
            ValorCausa = model.Processo?.ValorCausa,
            DataDistribuicao = model.Processo?.DataDistribuicao,
            ValorCondenacao = model.Processo?.ValorCondenacao,
        };
    }

    public class CasoPastaDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static CasoPastaDto FromModel(Pasta model) => new()
        {
            Id = model.Id,
            Nome = model.Nome,
        };
    }

    public class CasoClienteDto : EntityDto
    {
        public CasoClientePessoaDto Pessoa { get; set; }

        public CasoClienteQualificacaoDto? Qualificacao { get; set; }

        public bool Principal { get; set; }

        public static CasoClienteDto FromModel(CasoCliente model) => new()
        {
            Id = model.Id,
            Pessoa = CasoClientePessoaDto.FromModel(model.Pessoa),
            Qualificacao = model.Qualificacao != null ? CasoClienteQualificacaoDto.FromModel(model.Qualificacao) : null,
            Principal = model.Principal
        };
    }

    public class CasoClientePessoaDto : EntityDto
    {
        public string RazaoSocial { get; set; } = string.Empty;

        public static CasoClientePessoaDto FromModel(Pessoa model) => new()
        {
            Id = model.Id,
            RazaoSocial = model.RazaoSocial
        };
    }

    public class CasoClienteQualificacaoDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static CasoClienteQualificacaoDto FromModel(Qualificacao model) => new()
        {
            Id = model.Id,
            Nome = model.Nome
        };
    }

    public class CasoEnvolvidoDto : EntityDto
    {
        public CasoEnvolvidoPessoaDto Pessoa { get; set; }

        public CasoEnvolvidoQualificacaoDto? Qualificacao { get; set; }

        public static CasoEnvolvidoDto FromModel(CasoEnvolvido model) => new()
        {
            Id = model.Id,
            Pessoa = CasoEnvolvidoPessoaDto.FromModel(model.Pessoa),
            Qualificacao = model.Qualificacao != null ? CasoEnvolvidoQualificacaoDto.FromModel(model.Qualificacao) : null
        };
    }

    public class CasoEnvolvidoPessoaDto : EntityDto
    {
        public string RazaoSocial { get; set; } = string.Empty;

        public static CasoEnvolvidoPessoaDto FromModel(Pessoa model) => new()
        {
            Id = model.Id,
            RazaoSocial = model.RazaoSocial
        };
    }

    public class CasoEnvolvidoQualificacaoDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static CasoEnvolvidoQualificacaoDto FromModel(Qualificacao model) => new()
        {
            Id = model.Id,
            Nome = model.Nome
        };
    }

    public class CasoVaraDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static CasoVaraDto FromModel(Vara model) => new()
        {
            Id = model.Id,
            Nome = model.Nome
        };
    }

    public class CasoForoDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static CasoForoDto FromModel(Foro model) => new()
        {
            Id = model.Id,
            Nome = model.Nome
        };
    }

    public class AcaoDto : EntityDto
    {
        public string Nome { get; set; } = string.Empty;

        public static AcaoDto FromModel(Acao model) => new()
        {
            Id = model.Id,
            Nome = model.Nome
        };
    }
}
