using InnLex.Domain.Models.Agenda.Audiencia;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class TarefaMapping : EntityMapping<Tarefa>
    {
        public override void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Descricao).HasColumnType("varchar(500)");

            builder.Property(x => x.Data).HasColumnType("date");

            builder.Property(x => x.Tipo).HasColumnType("int");

            builder.Property(x => x.Prioridade).HasColumnType("int");

            builder.HasOne(x => x.Caso).WithMany(x => x.CasoTarefas).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Atendimento).WithMany(x => x.AtendimentoTarefas).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Responsavel).WithMany(x => x.Tarefas).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.TarefaEtiqueta).WithMany(x => x.Tarefas);
        }
    }

    public class PrazoMapping : EntityMapping<Prazo>
    {
        public override void Configure(EntityTypeBuilder<Prazo> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Titulo).HasColumnType("varchar(500)");

            builder.Property(x => x.DataLimite).HasColumnType("date");

            builder.Property(x => x.Alerta).HasColumnType("int");

            builder.Property(x => x.Observacao).HasColumnType("varchar(2000)");

            builder.HasOne(x => x.Caso).WithMany(x => x.CasoPrazos);

            builder.HasOne(x => x.Responsavel).WithMany(x => x.Prazos);

            builder.HasMany(x => x.PrazoEtiqueta).WithMany(x => x.Prazos).UsingEntity("PrazoEtiqueta");
        }
    }

    public class EventoMapping : EntityMapping<Evento>
    {
        public override void Configure(EntityTypeBuilder<Evento> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Titulo).HasColumnType("varchar(500)");

            builder.Property(x => x.DataInicio).HasColumnType("date");

            builder.Property(x => x.DataFim).HasColumnType("date");

            builder.Property(x => x.Alerta).HasColumnType("int");

            builder.Property(x => x.EnderecoLocal).HasColumnType("varchar(150)");

            builder.Property(x => x.Observacao).HasColumnType("varchar(2000)");

            builder.HasOne(x => x.Caso).WithMany(x => x.CasoEventos).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Atendimento).WithMany(x => x.AtendimentoEventos).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.EventoEtiqueta).WithMany(x => x.Eventos).UsingEntity("EventoEtiqueta");
        }
    }

    public class AudienciaMapping : EntityMapping<Audiencia>
    {
        public override void Configure(EntityTypeBuilder<Audiencia> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Titulo).HasColumnType("varchar(500)");

            builder.Property(x => x.Data).HasColumnType("date");

            builder.Property(x => x.Forum).HasColumnType("varchar(150)");

            builder.Property(x => x.Sala).HasColumnType("varchar(50)");

            builder.Property(x => x.EnderecoLocal).HasColumnType("varchar(150)");

            builder.Property(x => x.Observacao).HasColumnType("varchar(2000)");

            builder.HasOne(x => x.Caso).WithMany(x => x.CasoAudiencias).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.AudienciaEtiqueta).WithMany(x => x.Audiencias).UsingEntity("AudienciaEtiqueta");
        }
    }
}
