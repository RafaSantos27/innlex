using InnLex.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public abstract class EntityMapping<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : Entity
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property(x => x.Id).HasColumnOrder(0);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Ativo).HasColumnOrder(995);

            builder.Property(x => x.CriadoEm).HasColumnOrder(996);

            builder.HasOne(x => x.CriadoPor)
                   .WithMany()
                   .HasForeignKey(x => x.CriadoPorId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.AlteradoEm).HasColumnOrder(998);

            builder.HasOne(x => x.AlteradoPor)
                   .WithMany()
                   .HasForeignKey(x => x.AlteradoPorId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Ignore(x => x.ValidationResult);
        }
    }
}