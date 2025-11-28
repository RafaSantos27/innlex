using InnLex.Domain.Models.Equipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class EquipeMapping : EntityMapping<Equipe>
    {
        public override void Configure(EntityTypeBuilder<Equipe> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nome).HasColumnType("varchar(150)");

            builder.HasMany(x => x.EquipePessoas).WithOne(x => x.Equipe).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoAcessoEnvolvidos).WithOne(x => x.Equipe).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class EquipePessoaMapping : EntityMapping<EquipePessoa>
    {
        public override void Configure(EntityTypeBuilder<EquipePessoa> builder)
        {
            base.Configure(builder);
        }
    }
}
