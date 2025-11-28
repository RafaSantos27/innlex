using InnLex.Data.Query.Attributes;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Shared.Extensions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace InnLex.Api.Dtos.Atendimentos
{
    [AttributeQueryAlias("A")]
    public class AtendimentoListDto : EntityDto
    {
        public DateTime DataInicio { get; set; }

        public string Assunto { get; set; } = string.Empty;

        public Guid ResponsavelId { get; set; }

        public string Responsavel { get; set; } = string.Empty;

        public SituacaoAtendimento Situacao { get; set; }

        [AttributeEnumReference(nameof(Situacao))]
        public string SituacaoDescricao { get; set; } = string.Empty;

        public Prioridade Prioridade { get; set; }

        [AttributeEnumReference(nameof(Prioridade))]
        public string PrioridadeDescricao { get; set; } = string.Empty;

        public Guid ClienteId { get; set; }

        public string Cliente { get; set; } = string.Empty;
    }

    public class AtendimentoDto : EntityDto
    {
        public string Assunto { get; set; } = string.Empty;
        public string Responsavel { get; set; } = null!;
        public AtendimentoCasoDto? Caso { get; set; } = null;
        public DateTime DataInicio { get; set; }
        public SituacaoAtendimento Status { get; set; }
        public string StatusDescricao { get; set; } = string.Empty;
        public Prioridade Prioridade { get; set; }
        public string PrioridadeDescricao { get; set; } = string.Empty;

        public List<AtendimentoClienteDto> AtendimentoClientes = new();

        public static AtendimentoDto FromModel(Atendimento model) => new()
        {
            Id = model.Id,
            Assunto = model.Assunto,
            Responsavel = model.Responsavel.RazaoSocial,
            Caso = model.Caso != null ? AtendimentoCasoDto.FromModel(model.Caso) : null,
            DataInicio = model.DataInicio,
            Status = model.Status,
            StatusDescricao = model.Status.GetName(),
            Prioridade = model.Prioridade,
            PrioridadeDescricao = model.Prioridade.GetName(),
            AtendimentoClientes = model.AtendimentoClientes.Select(x => AtendimentoClienteDto.FromModel(x)).ToList()
        };
    }

    public class AtendimentoCasoDto : EntityDto
    {
        public string Titulo { get; set; } = string.Empty;

        public static AtendimentoCasoDto FromModel(Caso model) => new()
        {
            Id = model.Id,
            Titulo = model.Titulo
        };
    }

    public class AtendimentoClienteDto : EntityDto
    {
        public string RazaoSocial { get; set; } = string.Empty;

        public static AtendimentoClienteDto FromModel(AtendimentoCliente model) => new()
        {
            Id = model.Pessoa.Id,
            RazaoSocial = model.Pessoa.RazaoSocial
        };
    }

    public class AnotacaoDto : EntityDto
    {
        public string Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public bool Privado { get; set; }
        public string Responsavel { get; set; } = string.Empty;

        public static AnotacaoDto FromModel(Anotacao model) => new()
        {
            Id = model.Id,
            Descricao = model.Descricao,
            Data = model.Data,
            Privado = model.Privado,
            Responsavel = model.Responsavel.RazaoSocial
        };
    }
}
