using InnLex.Domain.Models.Casos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class CasoMapping : EntityMapping<Caso>
    {
        public override void Configure(EntityTypeBuilder<Caso> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Pasta).WithMany(x => x.Casos).OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.Titulo).HasColumnType("varchar(150)");

            builder.Property(x => x.Descricao).HasColumnType("nvarchar(max)");

            builder.Property(x => x.Observacao).HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.Responsavel).WithMany(x => x.Casos).OnDelete(DeleteBehavior.NoAction); ;

            builder.HasMany(x => x.CasoEtiquetas).WithMany(x => x.Casos);

            builder.HasMany(x => x.CasoClientes).WithOne(x => x.Caso).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoEnvolvidos).WithOne(x => x.Caso).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoAcessoEnvolvidos).WithOne(x => x.Caso).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class AcaoMapping : EntityMapping<Acao>
    {
        public override void Configure(EntityTypeBuilder<Acao> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");
            builder.HasMany(x => x.Processos).WithOne(x => x.Acao).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class CasoAcessoEnvolvidoMapping : EntityMapping<CasoAcessoEnvolvido>
    {
        public override void Configure(EntityTypeBuilder<CasoAcessoEnvolvido> builder)
        {
            base.Configure(builder);
        }
    }

    public class CasoClienteMapping : EntityMapping<CasoCliente>
    {
        public override void Configure(EntityTypeBuilder<CasoCliente> builder)
        {
            base.Configure(builder);
        }
    }

    public class CasoEnvolvidoMapping : EntityMapping<CasoEnvolvido>
    {
        public override void Configure(EntityTypeBuilder<CasoEnvolvido> builder)
        {
            base.Configure(builder);
        }
    }

    public class ForoMapping : EntityMapping<Foro>
    {
        public override void Configure(EntityTypeBuilder<Foro> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.HasMany(x => x.Processos).WithOne(x => x.Foro).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class PastaMapping : EntityMapping<Pasta>
    {
        public override void Configure(EntityTypeBuilder<Pasta> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.HasMany(x => x.Casos).WithOne(x => x.Pasta).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class ProcessoMapping : EntityMapping<Processo>
    {
        public override void Configure(EntityTypeBuilder<Processo> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Caso).WithOne(x => x.Processo).HasForeignKey<Processo>("CasoId").OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.Numero).HasColumnType("varchar(50)");

            builder.Property(x => x.Juizo).HasColumnType("bigint");

            builder.HasOne(x => x.Vara).WithMany(x => x.Processos).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Foro).WithMany(x => x.Processos).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Acao).WithMany(x => x.Processos).OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.Link).HasColumnType("varchar(150)");

            builder.Property(x => x.ValorCausa).HasColumnType("money");

            builder.Property(x => x.ValorCausa).HasColumnType("money");

            builder.Property(x => x.ValorCondenacao).HasColumnType("money");
        }
    }

    public class QualificacaoMapping : EntityMapping<Qualificacao>
    {
        public override void Configure(EntityTypeBuilder<Qualificacao> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.HasMany(x => x.CasoClientes).WithOne(x => x.Qualificacao).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoEnvolvidos).WithOne(x => x.Qualificacao).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class VaraMapping : EntityMapping<Vara>
    {
        public override void Configure(EntityTypeBuilder<Vara> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.HasMany(x => x.Processos).WithOne(x => x.Vara).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
