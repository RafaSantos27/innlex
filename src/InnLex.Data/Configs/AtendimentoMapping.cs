using InnLex.Domain.Models.Atendimentos;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Data.Configs
{
    public class AtendimentoMapping : EntityMapping<Atendimento>
    {
        public override void Configure(EntityTypeBuilder<Atendimento> builder)
        {
            base.Configure(builder);

            builder.HasMany(x => x.AtendimentoClientes).WithOne(x => x.Atendimento).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Anotacoes).WithOne(x => x.Atendimento).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Caso).WithMany(x => x.Atendimentos).OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.Assunto).HasColumnType("varchar(150)");

            builder.HasMany(x => x.AtendimentoClientes).WithOne(x => x.Atendimento).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Responsavel).WithMany(x => x.Atendimentos).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.AtendimentoEtiquetas).WithMany(x => x.Atendimentos);

            builder.Property(x => x.DataInicio).HasColumnType("datetime");
        }
    }

    public class AtendimentoClienteMapping : EntityMapping<AtendimentoCliente>
    {
        public override void Configure(EntityTypeBuilder<AtendimentoCliente> builder)
        {
            base.Configure(builder);
        }
    }

    public class AnotacaoMapping : EntityMapping<Anotacao>
    {
        public override void Configure(EntityTypeBuilder<Anotacao> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Descricao).HasColumnType("varchar(8000)");

            builder.Property(x => x.Data).HasColumnType("datetime");

            builder.HasOne(x => x.Atendimento).WithMany(x => x.Anotacoes).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Responsavel).WithMany(x => x.Anotacoes).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
